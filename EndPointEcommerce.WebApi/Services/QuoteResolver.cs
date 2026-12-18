// Copyright 2025 End Point Corporation. Apache License, version 2.0.

using System.Security.Principal;
using EndPointEcommerce.Domain.Entities;
using EndPointEcommerce.Domain.Exceptions;
using EndPointEcommerce.Domain.Interfaces;

namespace EndPointEcommerce.WebApi.Services;

public interface IQuoteResolver
{
    Task<Quote?> ResolveQuote(IPrincipal principal, HttpRequest request, string? quoteGuid = null);
}

public class QuoteResolver : IQuoteResolver
{
    private readonly IQuoteRepository _quoteRepository;
    private readonly IQuoteCookieManager _quoteCookieManager;
    private readonly ISessionHelper _sessionHelper;

    public QuoteResolver(
        IQuoteRepository quoteRepository,
        IQuoteCookieManager quoteCookieManager,
        ISessionHelper sessionHelper
    ) {
        _quoteRepository = quoteRepository;
        _quoteCookieManager = quoteCookieManager;
        _sessionHelper = sessionHelper;
    }

    public async Task<Quote?> ResolveQuote(IPrincipal principal, HttpRequest request, string? quoteGuid = null)
    {
        Quote? quoteFromCookie = await GetQuoteFromCookie(request);
        Quote? quoteFromGuid = await GetQuoteFromGuid(quoteGuid);
        Quote? quoteFromCustomer = _sessionHelper.IsAuthenticated(principal) ?
            await GetQuoteFromCustomer(principal) : null;

        return await ResolveQuoteForSession(principal, quoteFromCustomer, quoteFromCookie, quoteFromGuid);
    }

    private async Task<Quote?> GetQuoteFromCustomer(IPrincipal principal)
    {
        var customerId = await _sessionHelper.GetCustomerId(principal) ??
            throw new EntityNotFoundException("Customer not found");

        return await _quoteRepository.FindOpenByCustomerIdAsync(customerId);
    }

    private async Task<Quote?> GetQuoteFromCookie(HttpRequest request)
    {
        var quoteId = _quoteCookieManager.GetQuoteIdFromCookie(request);
        if (quoteId == null) return null;

        return await _quoteRepository.FindOpenByIdAsync(quoteId.Value);
    }

    private async Task<Quote?> GetQuoteFromGuid(string? quoteGuid)
    {
        if (!Guid.TryParse(quoteGuid, out var parsedGuid)) return null;

        return await _quoteRepository.FindOpenByGuidAsync(parsedGuid);
    }

    // Handles the case when merging quotes is necessary.
    // For example, when a user starts a quote as a guest and then logs in.
    // Or when they fetch a quote by GUID, when they already have a customer or cookie quote.
    private async Task<Quote?> ResolveQuoteForSession(
        IPrincipal principal,
        Quote? quoteFromCustomer,
        Quote? quoteFromCookie,
        Quote? quoteFromGuid
    ) {
        var selectedQuote = quoteFromCustomer ?? quoteFromCookie ?? quoteFromGuid;
        if (selectedQuote is null) return null;

        var otherQuotes = new[] { quoteFromCookie, quoteFromGuid }
            .OfType<Quote>()
            .Where(quote => !quote.Equals(selectedQuote))
            .DistinctBy(quote => quote.Id);

        foreach (var source in otherQuotes)
        {
            await MergeQuotes(selectedQuote, source);
            await CloseQuote(source);
        }

        if (_sessionHelper.IsAuthenticated(principal) && selectedQuote != null)
            await AssignToCustomer(principal, selectedQuote);

        return selectedQuote;
    }

    private async Task AssignToCustomer(IPrincipal principal, Quote quoteFromCookie)
    {
        quoteFromCookie.CustomerId = await _sessionHelper.GetCustomerId(principal);
        await _quoteRepository.UpdateAsync(quoteFromCookie);
    }

    private async Task MergeQuotes(Quote to, Quote from)
    {
        to.IncludeItemsFrom(from);
        await _quoteRepository.UpdateAsync(to);
    }

    private async Task CloseQuote(Quote quote)
    {
        quote.Close();
        await _quoteRepository.UpdateAsync(quote);
    }
}
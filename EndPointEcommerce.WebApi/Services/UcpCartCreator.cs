using EndPointEcommerce.Domain.Entities;
using EndPointEcommerce.Domain.Exceptions;
using EndPointEcommerce.Domain.Interfaces;
using EndPointEcommerce.WebApi.ResourceModels;

namespace EndPointEcommerce.WebApi.Services;

public interface IUcpCartCreator
{
    Task<UcpCartResponse> CreateCart(UcpCartRequest request, string? apiKey);
}

public class UcpCartCreator : IUcpCartCreator
{
    private readonly IQuoteRepository _quoteRepository;
    private readonly IProductRepository _productRepository;
    private readonly ISettingRepository _settingRepository;
    private readonly ILogger<UcpCartCreator> _logger;
    private readonly string _ucpContinueUrl;

    public UcpCartCreator(
        IQuoteRepository quoteRepository,
        IProductRepository productRepository,
        ISettingRepository settingRepository,
        ILogger<UcpCartCreator> logger,
        IConfiguration config
    ) {
        _quoteRepository = quoteRepository;
        _productRepository = productRepository;
        _settingRepository = settingRepository;
        _logger = logger;
        _ucpContinueUrl = config["UcpContinueUrl"]!;
    }

    public async Task<UcpCartResponse> CreateCart(UcpCartRequest request, string? apiKey)
    {
        await ValidateApiKey(apiKey);

        var quote = await BuildQuote(request);

        await _quoteRepository.AddAsync(quote);

        return UcpCartResponse.FromEntity(quote, _ucpContinueUrl);
    }

    private async Task ValidateApiKey(string? apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey.Length > 256)
        {
            throw new UnauthorizedAccessException("Invalid Google UCP API key.");
        }

        var setting = await _settingRepository.FindByKeyAsync(Setting.GoogleUcpApiKey);
        if (setting is null)
        {
            _logger.LogError("The Google UCP API key setting is missing from the database.");
            throw new UnauthorizedAccessException("Invalid Google UCP API key.");
        }

        if (string.IsNullOrWhiteSpace(setting.Value) || apiKey != setting.Value)
        {
            throw new UnauthorizedAccessException("Invalid Google UCP API key.");
        }
    }

    private async Task<Domain.Entities.Quote> BuildQuote(UcpCartRequest request)
    {
        var quote = new Domain.Entities.Quote { IsOpen = true };

        foreach (var item in request.LineItems)
        {
            var productId = int.TryParse(item.Item.Id, out var id) ?
                id : throw new EntityNotFoundException("Product not found");
            var product = await _productRepository.FindByIdAsync(productId) ??
                throw new EntityNotFoundException("Product not found");

            var quoteItem = Domain.Entities.QuoteItem.Build(quote, product, item.Quantity);
            quote.Items.Add(quoteItem);
        }

        return quote;
    }
}
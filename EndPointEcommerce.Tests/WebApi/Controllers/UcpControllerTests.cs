// Copyright 2025 End Point Corporation. Apache License, version 2.0.
#pragma warning disable xUnit1051

using System.Net;
using System.Net.Http.Json;
using EndPointEcommerce.Domain.Entities;
using EndPointEcommerce.Tests.Fixtures;
using EndPointEcommerce.WebApi;
using EndPointEcommerce.WebApi.ResourceModels;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Product = EndPointEcommerce.Domain.Entities.Product;

namespace EndPointEcommerce.Tests.WebApi.Controllers;

public class UcpControllerTests : IntegrationTests
{
    private const string ApiKey = "test-key";

    public UcpControllerTests(WebApplicationFactory<Program> factory, DatabaseFixture database) :
        base(factory, database) { }

    private async Task ConfigureSetting(string? value)
    {
        var updatedRows = await dbContext.Settings
            .Where(setting => setting.Key == Setting.GoogleUcpApiKey)
            .ExecuteUpdateAsync(setters => setters.SetProperty(setting => setting.Value, value));
        Assert.Equal(1, updatedRows);
        dbContext.ChangeTracker.Clear();
    }

    private async Task<Product> CreateProduct()
    {
        var product = new Product { Name = "test_product", Sku = "test_sku", BasePrice = 12.34m };
        dbContext.Products.Add(product);
        await dbContext.SaveChangesAsync();
        return product;
    }

    private static HttpRequestMessage CreateRequest(int productId, params string[] apiKeys)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/Ucp/Carts")
        {
            Content = JsonContent.Create(new
            {
                line_items = new[] { new { item = new { id = productId.ToString() }, quantity = 2 } }
            })
        };
        if (apiKeys.Length > 0)
        {
            request.Headers.TryAddWithoutValidation("X-API-Key", apiKeys);
        }

        return request;
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("wrong-key")]
    [InlineData("TEST-KEY")]
    public async Task PostCarts_RejectsInvalidHeaders(string? apiKey)
    {
        // Arrange
        await ConfigureSetting(ApiKey);
        var quoteCount = await dbContext.Quotes.CountAsync();
        using var client = CreateHttpClient();
        using var request = apiKey is null ? CreateRequest(1) : CreateRequest(1, apiKey);

        // Act
        using var response = await client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(quoteCount, await dbContext.Quotes.CountAsync());
    }

    [Fact]
    public async Task PostCarts_RejectsMultipleHeaders()
    {
        // Arrange
        await ConfigureSetting(ApiKey);
        var quoteCount = await dbContext.Quotes.CountAsync();
        using var client = CreateHttpClient();
        using var multipleHeaders = CreateRequest(1, ApiKey, ApiKey);

        // Act
        using var multipleResponse = await client.SendAsync(multipleHeaders);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, multipleResponse.StatusCode);
        Assert.Equal(quoteCount, await dbContext.Quotes.CountAsync());
    }

    [Fact]
    public async Task PostCarts_RejectsOversizedHeaders()
    {
        // Arrange
        await ConfigureSetting(ApiKey);
        var quoteCount = await dbContext.Quotes.CountAsync();
        using var client = CreateHttpClient();
        using var oversizedHeader = CreateRequest(1, new string('a', 257));

        // Act
        using var oversizedResponse = await client.SendAsync(oversizedHeader);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, oversizedResponse.StatusCode);
        Assert.Equal(quoteCount, await dbContext.Quotes.CountAsync());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task PostCarts_RejectsUnconfiguredKey(string? value)
    {
        // Arrange
        await ConfigureSetting(value);
        var quoteCount = await dbContext.Quotes.CountAsync();
        using var client = CreateHttpClient();
        using var request = CreateRequest(1, ApiKey);

        // Act
        using var response = await client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(quoteCount, await dbContext.Quotes.CountAsync());
    }

    [Fact]
    public async Task PostCarts_RejectsMissingSetting()
    {
        // Arrange
        await dbContext.Settings
            .Where(setting => setting.Key == Setting.GoogleUcpApiKey)
            .ExecuteDeleteAsync();
        dbContext.ChangeTracker.Clear();
        var quoteCount = await dbContext.Quotes.CountAsync();
        using var client = CreateHttpClient();
        using var request = CreateRequest(1, ApiKey);

        // Act
        using var response = await client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(quoteCount, await dbContext.Quotes.CountAsync());
    }

    [Fact]
    public async Task PostCarts_AcceptsKeyAtMaximumLength()
    {
        // Arrange
        var apiKey = new string('a', 256);
        await ConfigureSetting(apiKey);
        var product = await CreateProduct();
        var quoteCount = await dbContext.Quotes.CountAsync();
        using var client = CreateHttpClient();
        using var request = CreateRequest(product.Id, apiKey);

        // Act
        using var response = await client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(quoteCount + 1, await dbContext.Quotes.CountAsync());
    }

    [Fact]
    public async Task PostCarts_AcceptsConfiguredKeyAndObservesRotationAndClearing()
    {
        // Arrange
        await ConfigureSetting(ApiKey);
        var product = await CreateProduct();
        var quoteCount = await dbContext.Quotes.CountAsync();
        using var client = CreateHttpClient();
        using var validRequest = CreateRequest(product.Id, ApiKey);

        // Act
        using var validResponse = await client.SendAsync(validRequest);
        var cart = await validResponse.Content.ReadFromJsonAsync<UcpCartResponse>();

        // Assert
        Assert.Equal(HttpStatusCode.OK, validResponse.StatusCode);
        Assert.NotNull(cart);
        Assert.Equal("USD", cart.Currency);
        var item = Assert.Single(cart.LineItems);
        Assert.Equal(product.Id.ToString(), item.Item.Id);
        Assert.Equal(1234, item.Item.Price);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(2468, cart.Totals.Single(total => total.Type == "total").Amount);
        Assert.True(Guid.TryParse(cart.Id, out var cartId));
        var quote = await dbContext.Quotes.AsNoTracking().Include(quote => quote.Items)
            .SingleAsync(quote => quote.Guid == cartId);
        var quoteItem = Assert.Single(quote.Items);
        Assert.Equal(product.Id, quoteItem.ProductId);
        Assert.Equal(2, quoteItem.Quantity);

        // Arrange
        await ConfigureSetting("rotated-key");
        using var oldRequest = CreateRequest(product.Id, ApiKey);
        using var newRequest = CreateRequest(product.Id, "rotated-key");

        // Act
        using var oldResponse = await client.SendAsync(oldRequest);
        using var newResponse = await client.SendAsync(newRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, oldResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newResponse.StatusCode);

        // Arrange
        await ConfigureSetting(null);
        using var clearedRequest = CreateRequest(product.Id, "rotated-key");

        // Act
        using var clearedResponse = await client.SendAsync(clearedRequest);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, clearedResponse.StatusCode);
        Assert.Equal(quoteCount + 2, await dbContext.Quotes.CountAsync());
    }
}

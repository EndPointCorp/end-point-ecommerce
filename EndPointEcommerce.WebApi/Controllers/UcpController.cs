// Copyright 2025 End Point Corporation. Apache License, version 2.0.

using Microsoft.AspNetCore.Mvc;
using EndPointEcommerce.WebApi.ResourceModels;
using EndPointEcommerce.WebApi.Services;
using EndPointEcommerce.Domain.Services;
using EndPointEcommerce.Domain.Exceptions;
using EndPointEcommerce.Domain.Interfaces;
using EndPointEcommerce.Domain.Entities;

namespace EndPointEcommerce.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UcpController : ControllerBase
    {
        private readonly IQuoteRepository _quoteRepository;
        private readonly IProductRepository _productRepository;
        private readonly ISettingRepository _settingRepository;
        private readonly ILogger<UcpController> _logger;
        private readonly string _ucpContinueUrl;

        public UcpController(
            IQuoteRepository quoteRepository,
            IProductRepository productRepository,
            ISettingRepository settingRepository,
            ILogger<UcpController> logger,
            IConfiguration config
        )
        {
            _quoteRepository = quoteRepository;
            _productRepository = productRepository;
            _settingRepository = settingRepository;
            _logger = logger;
            _ucpContinueUrl = config["UcpContinueUrl"]!;
        }

        // POST: api/Ucp/Carts
        [HttpPost("Carts")]
        public async Task<ActionResult<UcpCartResponse>> PostCarts(
            [FromHeader(Name = "X-API-Key")] string? apiKey,
            [FromBody] UcpCartRequest payload
        ) {
            if (Request.Headers["X-API-Key"].Count != 1 || string.IsNullOrWhiteSpace(apiKey) || apiKey.Length > 256)
            {
                return Unauthorized();
            }

            var setting = await _settingRepository.FindByKeyAsync(Setting.GoogleUcpApiKey);
            if (setting is null)
            {
                _logger.LogError("The Google UCP API key setting is missing from the database.");
                return Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(setting.Value) || apiKey != setting.Value)
            {
                return Unauthorized();
            }

            try
            {
                var quote = new Domain.Entities.Quote { IsOpen = true };

                foreach (var item in payload.LineItems)
                {
                    var productId = int.TryParse(item.Item.Id, out var id) ?
                        id : throw new EntityNotFoundException("Product not found");
                    var product = await _productRepository.FindByIdAsync(productId) ??
                        throw new EntityNotFoundException("Product not found");

                    var quoteItem = Domain.Entities.QuoteItem.Build(quote, product, item.Quantity);
                    quote.Items.Add(quoteItem);
                }

                await _quoteRepository.AddAsync(quote);

                var response = new UcpCartResponse
                {
                    Id = quote.Guid.ToString(),
                    LineItems = quote.Items.Select(item => new UcpCartResponse.UcpCartResponseLineItem
                    {
                        Id = item.Id.ToString(),
                        Item = new()
                        {
                            Id = item.ProductId.ToString(),
                            Title = item.Product.Name,
                            Price = ToMinorUnits(item.UnitPrice)
                        },
                        Quantity = item.Quantity,
                        Totals =
                        [
                            new()
                            {
                                Type = "subtotal",
                                Amount = ToMinorUnits(item.TotalPrice)
                            },
                            new()
                            {
                                Type = "total",
                                Amount = ToMinorUnits(item.Total)
                            }
                        ]
                    }).ToList(),
                    Currency = "USD",
                    Totals =
                    [
                        new()
                        {
                            Type = "subtotal",
                            Amount = ToMinorUnits(quote.Subtotal)
                        },
                        new()
                        {
                            Type = "total",
                            Amount = ToMinorUnits(quote.Total),
                            DisplayText = "Estimated total (taxes calculated at checkout)"
                        }
                    ],
                    ContinueUrl = $"{_ucpContinueUrl}{quote.Guid}",
                    ExpiresAt = DateTimeOffset.UtcNow.AddDays(7)
                };

                return Ok(response);
            }
            catch (EntityNotFoundException ex)
            {
                return NotFound(new ErrorMessage(ex));
            }
        }

        private static long ToMinorUnits(decimal amount) =>
            decimal.ToInt64(decimal.Round(amount * 100m, 0, MidpointRounding.AwayFromZero));
    }
    
}

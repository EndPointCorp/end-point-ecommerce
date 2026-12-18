// Copyright 2025 End Point Corporation. Apache License, version 2.0.

using System.Text.Json.Serialization;

namespace EndPointEcommerce.WebApi.ResourceModels;

public class UcpCartResponse
{
    [JsonPropertyName("ucp")]
    public UcpProtocolInfo Ucp { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = default!;

    [JsonPropertyName("line_items")]
    public List<UcpCartResponseLineItem> LineItems { get; set; } = [];

    [JsonPropertyName("currency")]
    public string Currency { get; set; } = default!;

    [JsonPropertyName("totals")]
    public List<UcpCartTotal> Totals { get; set; } = [];

    [JsonPropertyName("continue_url")]
    public string ContinueUrl { get; set; } = default!;

    [JsonPropertyName("expires_at")]
    public DateTimeOffset ExpiresAt { get; set; }

    public class UcpProtocolInfo
    {
        [JsonPropertyName("version")]
        public string Version { get; set; } = "2026-04-08";

        [JsonPropertyName("capabilities")]
        public Dictionary<string, List<UcpCapability>> Capabilities { get; set; } = new()
        {
            ["dev.ucp.shopping.cart"] = [new() { Version = "2026-04-08" }]
        };

        public class UcpCapability
        {
            [JsonPropertyName("version")]
            public string Version { get; set; } = default!;
        }
    }

    public class UcpCartResponseLineItem
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = default!;

        [JsonPropertyName("item")]
        public UcpCartResponseItem Item { get; set; } = default!;

        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        [JsonPropertyName("totals")]
        public List<UcpCartTotal> Totals { get; set; } = [];

        public class UcpCartResponseItem
        {
            [JsonPropertyName("id")]
            public string Id { get; set; } = default!;

            [JsonPropertyName("title")]
            public string Title { get; set; } = default!;

            [JsonPropertyName("price")]
            public long Price { get; set; }
        }
    }

    public class UcpCartTotal
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = default!;

        [JsonPropertyName("amount")]
        public long Amount { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        [JsonPropertyName("display_text")]
        public string? DisplayText { get; set; }
    }

    public static UcpCartResponse FromEntity(Domain.Entities.Quote quote, string ucpContinueUrl)
    {
        return new UcpCartResponse
        {
            Id = quote.Guid.ToString(),
            LineItems = quote.Items.Select(item => new UcpCartResponseLineItem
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
            ContinueUrl = $"{ucpContinueUrl}{quote.Guid}",
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(7)
        };
    }

    private static long ToMinorUnits(decimal amount) =>
        decimal.ToInt64(decimal.Round(amount * 100m, 0, MidpointRounding.AwayFromZero));
}

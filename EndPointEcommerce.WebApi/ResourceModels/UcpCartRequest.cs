// Copyright 2025 End Point Corporation. Apache License, version 2.0.

using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace EndPointEcommerce.WebApi.ResourceModels;

public class UcpCartRequest
{
    [Required]
    [JsonPropertyName("line_items")]
    public List<UcpCartRequestLineItem> LineItems { get; set; } = [];

    public class UcpCartRequestLineItem
    {
        [Required]
        [JsonPropertyName("item")]
        public UcpCartRequestItem Item { get; set; } = default!;

        [Required]
        [JsonPropertyName("quantity")]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;
    }

    public class UcpCartRequestItem
    {
        [Required]
        [JsonPropertyName("id")]
        public string Id { get; set; } = default!;
    }
}


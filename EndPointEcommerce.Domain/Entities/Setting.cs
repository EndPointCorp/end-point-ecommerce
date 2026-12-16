// Copyright 2025 End Point Corporation. Apache License, version 2.0.

using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EndPointEcommerce.Domain.Entities;

[Index(nameof(Key), IsUnique = true)]
public class Setting : BaseEntity
{
    public const string GoogleUcpApiKey = "GoogleUcpApiKey";

    [MaxLength(128)]
    public required string Key { get; set; }

    [MaxLength(256)]
    public string? Value { get; set; }
}

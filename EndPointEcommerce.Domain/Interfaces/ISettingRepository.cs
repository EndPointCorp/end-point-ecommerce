// Copyright 2025 End Point Corporation. Apache License, version 2.0.

using EndPointEcommerce.Domain.Entities;

namespace EndPointEcommerce.Domain.Interfaces;

/// <summary>
/// Settings repository interface.
/// </summary>
public interface ISettingRepository
{
    Task<Setting?> FindByKeyAsync(string key);
    Task<bool> UpdateValueAsync(string key, string? value);
}

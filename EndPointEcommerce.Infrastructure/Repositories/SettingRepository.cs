// Copyright 2025 End Point Corporation. Apache License, version 2.0.

using EndPointEcommerce.Domain.Entities;
using EndPointEcommerce.Domain.Interfaces;
using EndPointEcommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EndPointEcommerce.Infrastructure.Repositories;

/// <summary>
/// Repository class for a Setting entity.
/// </summary>
public class SettingRepository : ISettingRepository
{
    private readonly EndPointEcommerceDbContext _context;

    public SettingRepository(EndPointEcommerceDbContext context)
    {
        _context = context;
    }

    public async Task<Setting?> FindByKeyAsync(string key)
    {
        return await _context.Settings.SingleOrDefaultAsync(setting => setting.Key == key);
    }

    public async Task<bool> UpdateValueAsync(string key, string? value)
    {
        var updatedRows = await _context.Settings
            .Where(setting => setting.Key == key)
            .ExecuteUpdateAsync(setters => setters.SetProperty(setting => setting.Value, value));

        return updatedRows == 1;
    }
}

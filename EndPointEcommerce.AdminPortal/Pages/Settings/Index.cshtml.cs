// Copyright 2025 End Point Corporation. Apache License, version 2.0.

using System.ComponentModel.DataAnnotations;
using EndPointEcommerce.Domain.Entities;
using EndPointEcommerce.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EndPointEcommerce.AdminPortal.Pages.Settings;

[Authorize(Roles = "Admin")]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class IndexModel : PageModel
{
    private readonly ISettingRepository _settingRepository;

    public IndexModel(ISettingRepository settingRepository)
    {
        _settingRepository = settingRepository;
    }

    [BindProperty]
    [StringLength(256)]
    public string? GoogleUcpApiKey { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var setting = await _settingRepository.FindByKeyAsync(Setting.GoogleUcpApiKey) ??
            throw new InvalidOperationException("The Google UCP API key setting is missing from the database.");

        GoogleUcpApiKey = setting.Value;
        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var value = GoogleUcpApiKey;
        if (string.IsNullOrWhiteSpace(value))
        {
            value = null;
        }

        var updated = await _settingRepository.UpdateValueAsync(Setting.GoogleUcpApiKey, value);
        if (!updated)
        {
            throw new InvalidOperationException("The Google UCP API key setting is missing from the database.");
        }

        return RedirectToPage("./Index");
    }
}

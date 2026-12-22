// Copyright 2026 End Point Corporation. Apache License, version 2.0.

using EndPointEcommerce.Domain.Entities;
using EndPointEcommerce.WebStoreBrowserTests.Fixtures;
using Microsoft.Playwright;
using Xunit;

namespace EndPointEcommerce.WebStoreBrowserTests;

public sealed class HomeTests : WebStorePageTest
{
    public HomeTests(WebStoreTestEnvFixture env) : base(env) { }

    [Fact]
    public async Task HasTitle()
    {
        await Page.GotoAsync(WebStoreUrl);

        await Expect(Page).ToHaveTitleAsync("End Point Ecommerce");
    }

    [Fact]
    public async Task Home_displays_product_loaded_from_the_api()
    {
        await using (var dbContext = Database.CreateDbContext())
        {
            dbContext.Products.Add(new Product
            {
                Name = "Browser Test Product",
                UrlKey = "browser-test-product",
                Sku = "BROWSER-TEST",
                BasePrice = 19.99m
            });

            await dbContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        await Page.GotoAsync(WebStoreUrl);

        await Expect(Page.GetByRole(AriaRole.Heading, new()
        {
            Name = "End Point Ecommerce",
            Exact = true
        })).ToBeVisibleAsync();

        await Expect(Page.GetByRole(AriaRole.Link, new()
        {
            Name = "Browser Test Product",
            Exact = true
        })).ToBeVisibleAsync();
    }
}

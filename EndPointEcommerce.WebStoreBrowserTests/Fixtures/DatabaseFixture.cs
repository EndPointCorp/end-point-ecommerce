// Copyright 2026 End Point Corporation. Apache License, version 2.0.

using EndPointEcommerce.Infrastructure.Data;
using EndPointEcommerce.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EndPointEcommerce.WebStoreBrowserTests.Fixtures;

public sealed class DatabaseFixture
{
    public IConfiguration Configuration { get; private set; }

    public DatabaseFixture()
    {
        Configuration = ConfigurationLoader.LoadConfiguration();
    }

    public EndPointEcommerceDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<EndPointEcommerceDbContext>()
            .UseNpgsql(Configuration.GetConnectionString("EndPointEcommerceDbContext"))
            .UseSnakeCaseNamingConvention()
            // Useful for debugging. Uncomment for more verbose logs.
            // .UseLoggerFactory(LoggerFactory.Create(builder => builder.AddConsole()))
            // .EnableSensitiveDataLogging()
            .Options;

        return new EndPointEcommerceDbContext(options);
    }

    public void Recreate()
    {
        using var dbContext = CreateDbContext();
        dbContext.Database.EnsureDeleted();
        dbContext.Database.EnsureCreated();
    }

    public void Truncate()
    {
        using var dbContext = CreateDbContext();
        dbContext.Database.ExecuteSqlRaw("TRUNCATE TABLE products, categories, images, quotes, quote_items, orders, order_items, coupons, customers, users, user_claims, role_claims, user_roles, addresses RESTART IDENTITY CASCADE");
    }
}

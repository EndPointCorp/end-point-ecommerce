using Microsoft.Playwright;
using Microsoft.Playwright.Xunit.v3;

namespace EndPointEcommerce.WebStoreBrowserTests.Fixtures;

public abstract class WebStorePageTest : PageTest
{
    public DatabaseFixture Database { get; private set; }
    public string WebStoreUrl { get; private set; }

    public WebStorePageTest(WebStoreTestEnvFixture env)
    {
        Database = env.Database;
        WebStoreUrl = env.WebStoreUrl.ToString();
    }

    public override ValueTask InitializeAsync()
    {
        Database.Truncate();
        return base.InitializeAsync();
    }

    public override BrowserNewContextOptions ContextOptions()
    {
        var options = base.ContextOptions();
        options.IgnoreHTTPSErrors = true;
        return options;
    }
}

// Copyright 2026 End Point Corporation. Apache License, version 2.0.

using System.Diagnostics;
using System.Net.Sockets;
using EndPointEcommerce.Tests.Fixtures;
using Microsoft.Extensions.Configuration;
using Xunit;

[assembly: AssemblyFixture(typeof(EndPointEcommerce.WebStoreBrowserTests.Fixtures.WebStoreTestEnvFixture))]

namespace EndPointEcommerce.WebStoreBrowserTests.Fixtures;

// Starts the WebApi and the WebStore, and recreates the database once for the whole test run.
// Stops them when the run ends.
public sealed class WebStoreTestEnvFixture : IAsyncLifetime
{
    public Uri WebApiUrl { get; private set; }
    public Uri WebStoreUrl { get; private set; }
    public DatabaseFixture Database { get; private set; }

    private static readonly TimeSpan _startupTimeout = TimeSpan.FromMinutes(3);

    private readonly IConfiguration _configuration;

    private readonly string _connectionString;
    private readonly string _webApiProjectDirectory;
    private readonly string _webStoreProjectDirectory;

    private Process? _webApi;
    private Process? _webStore;

    public WebStoreTestEnvFixture()
    {
        _configuration = ConfigurationLoader.LoadConfiguration();
        Database = new DatabaseFixture();

        WebApiUrl = new(_configuration.GetValue<string>("WebApiUrl")!);
        WebStoreUrl = new(_configuration.GetValue<string>("WebStoreUrl")!);

        _connectionString = _configuration.GetConnectionString("EndPointEcommerceDbContext")!;
        _webApiProjectDirectory = _configuration.GetValue<string>("WebApiProjectDirectory")!;
        _webStoreProjectDirectory = _configuration.GetValue<string>("WebStoreProjectDirectory")!;
    }

    public async ValueTask InitializeAsync()
    {
        Console.WriteLine("Initializing WebAppsFixture...");

        Console.WriteLine("Recreating database...");
        Database.Recreate();

        Console.WriteLine("Ensuring ports are free...");
        EnsurePortIsFree(WebApiUrl);
        EnsurePortIsFree(WebStoreUrl);

        try
        {
            Console.WriteLine("Starting WebApi...");
            _webApi = StartProcess(
                _webApiProjectDirectory,
                env => { env["ConnectionStrings__EndPointEcommerceDbContext"] = _connectionString; }
            );
            await WaitUntilReady(new Uri(WebApiUrl, "/healthz"));

            Console.WriteLine("Starting WebStore...");
            _webStore = StartProcess(_webStoreProjectDirectory);
            await WaitUntilReady(WebStoreUrl);
        }
        catch
        {
            Console.WriteLine("An error occurred while starting the web apps.");
            await DisposeAsync();
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        Console.WriteLine("Closing apps...");
        if (_webStore is not null) await ExitProcess(_webStore);
        if (_webApi is not null) await ExitProcess(_webApi);

        _webStore = null;
        _webApi = null;
    }

    public static void EnsurePortIsFree(Uri url)
    {
        using var client = new TcpClient();

        try
        {
            client.Connect(url.Host, url.Port);
        }
        catch (SocketException)
        {
            return;
        }

        throw new InvalidOperationException($"Port {url.Port} is already in use.");
    }

    public static Process StartProcess(
        string projectDirectory,
        Action<IDictionary<string, string?>>? configureEnvironment = null
    ) {
        var startInfo = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = projectDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            ArgumentList = { "run", "--launch-profile", "https" }
        };

        configureEnvironment?.Invoke(startInfo.Environment);

        var process = new Process { StartInfo = startInfo };

        process.OutputDataReceived += (_, e) => Console.WriteLine(e.Data);
        process.ErrorDataReceived += (_, e) => Console.WriteLine(e.Data);

        if (!process.Start())
            throw new InvalidOperationException($"Could not start project {projectDirectory}.");

        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        return process;
    }

    public static async Task WaitUntilReady(Uri url)
    {
        using var client = new HttpClient();
        using var timeout = new CancellationTokenSource(_startupTimeout);

        try
        {
            while (true)
            {
                try
                {
                    using var response = await client.GetAsync(url, timeout.Token);
                    if (response.IsSuccessStatusCode) return;
                }
                catch (HttpRequestException) { }
                catch (OperationCanceledException) when (!timeout.IsCancellationRequested) { }

                await Task.Delay(500, timeout.Token);
            }
        }
        catch (OperationCanceledException)
        {
            throw new TimeoutException($"{url} was not ready within {_startupTimeout}.");
        }
    }

    public static async Task ExitProcess(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                await process.WaitForExitAsync(cts.Token);
            }
        }
        finally
        {
            process.Dispose();
        }
    }
}

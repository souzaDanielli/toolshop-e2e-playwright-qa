using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using ToolshopE2E.Pages;

namespace ToolshopE2E.Support;

public abstract class BaseTest : PageTest
{
    public static readonly string ArtifactsDir = Path.Combine(AppContext.BaseDirectory, "playwright-artifacts");

    private readonly string _artifactName;

    protected BaseTest()
    {
        _artifactName = $"{GetType().Name}-{DateTime.Now:yyyyMMdd-HHmmss}-{Guid.NewGuid().ToString("N")[..6]}";
    }

    public override BrowserNewContextOptions ContextOptions()
    {
    
        Playwright.Selectors.SetTestIdAttribute(TestSettings.TestIdAttribute);

        return new BrowserNewContextOptions
        {
            BaseURL = TestSettings.BaseUrl,
            ViewportSize = new ViewportSize { Width = 1280, Height = 720 },
            RecordVideoDir = Path.Combine(ArtifactsDir, "videos"),
        };
    }

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();

        await Context.Tracing.StartAsync(new TracingStartOptions
        {
            Title = _artifactName,
            Screenshots = true,
            Snapshots = true,
            Sources = true,
        });
    }

    public override async Task DisposeAsync()
    {
        
        var failed = !TestOk;
        var video = Page.Video;

        if (failed)
        {
            await Page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = Path.Combine(ArtifactsDir, "screenshots", $"{_artifactName}.png"),
                FullPage = true,
            });
        }

        await Context.Tracing.StopAsync(new TracingStopOptions
        {
            Path = failed ? Path.Combine(ArtifactsDir, "traces", $"{_artifactName}.zip") : null,
        });


        await Context.CloseAsync();

        if (video is not null)
        {
            if (failed)
                await video.SaveAsAsync(Path.Combine(ArtifactsDir, "videos", $"{_artifactName}.webm"));
            await video.DeleteAsync();
        }

        await base.DisposeAsync();
    }

    protected async Task LoginComoUsuarioAsync()
    {
        var loginPage = new LoginPage(Page);
        await loginPage.GotoAsync();
        await loginPage.LoginAsync(TestSettings.UserEmail, TestSettings.UserPassword);
        await Expect(Page).ToHaveURLAsync(new Regex("/account$"));
    }
}

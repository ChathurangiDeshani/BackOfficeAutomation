using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;

namespace TestAutomation.Base
{
    public class BaseTest
    {
        protected IPlaywright playwright;
        protected IBrowser browser;
        protected IBrowserContext context;
        protected IPage page;

        [SetUp]
        public async Task Setup()
        {
            playwright = await Playwright.CreateAsync();

            browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false,
                    SlowMo = 200 // To help to see action.
                });

            // Create context (important)
            context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                IgnoreHTTPSErrors = true // important for dev sites
            });

            page = await context.NewPageAsync();

            Console.WriteLine("Browser launched successfully");
        }

        [TearDown]
        public async Task TearDown()
        {
            // Take screenshot if test fails
            if (TestContext.CurrentContext.Result.Outcome.Status
                == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                await page.ScreenshotAsync(new()
                {
                    Path = $"Screenshots/{TestContext.CurrentContext.Test.Name}.png",
                    FullPage = true
                });
            }

            //temporarycomment

            //await context.CloseAsync();
            //await browser.CloseAsync();

            playwright.Dispose();
        }
    }
}

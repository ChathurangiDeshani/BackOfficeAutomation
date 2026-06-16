using Microsoft.Playwright;

namespace TestAutomation.Pages
{
    public class LoginPage
    {

        private readonly IPage _page;

        public LoginPage(IPage page)
        {
            _page = page;
        }

        // Locators
        private ILocator Username => _page.Locator("#login24x-username");
        private ILocator Password => _page.Locator("#login24x-password");
        private ILocator LoadLocationsBtn => _page.Locator("button:has-text('Load Locations')");
        private ILocator LocationDropdown => _page.Locator(".auth-select__control");

        //private ILocator FinalLoginBtn => _page.Locator("button:has-text('Log In')"); not stable
        private ILocator FinalLoginBtn => _page.Locator("button[type='submit']");

        // Actions
        public async Task GoToLoginPage()
        {

            Console.WriteLine("Navigating to login...");

            await _page.GotoAsync(
                "https://dev-testing.24x7retail.com/login",
                //"http://localhost:3000/",

                new PageGotoOptions
                {
                    Timeout = 60000,
                    WaitUntil = WaitUntilState.DOMContentLoaded
                });

            // 🔥 WAIT until loading screen disappears
            await _page.Locator("text=Loading Application Shell...")
                .WaitForAsync(new()
                {
                    State = WaitForSelectorState.Hidden,
                    Timeout = 60000
                });

            Console.WriteLine("App fully loaded");
        }

        public async Task EnterCredentials(string user, string pass)
        {
            await Username.FillAsync(user);
            await Password.FillAsync(pass);
        }

        public async Task ClickLoadLocations()
        {
            await LoadLocationsBtn.ClickAsync();

        }

        public async Task SelectLocation(string locationName)
        {

            // Click dropdown
            await LocationDropdown.ClickAsync();

            // Wait until dropdown options container appears
            var dropdownOptions = _page.Locator(".auth-select__menu");

            await dropdownOptions.WaitForAsync();  // 🔥 VERY IMPORTANT

            // Now find option
            var option = _page.Locator(".auth-select__option", new() { HasText = locationName });

            await option.WaitForAsync();
            await option.ClickAsync();
        }

        public async Task ClickFinalLogin()
        {
            await FinalLoginBtn.WaitForAsync();
            await FinalLoginBtn.ClickAsync();
        }

        // Full Flow Method (Best Practice 🔥)
        public async Task CompleteLogin(string user, string pass, string location)
        {
            await EnterCredentials(user, pass);
            await ClickLoadLocations();

            // Wait until dropdown is visible and ready
            await LocationDropdown.WaitForAsync(new() { State = WaitForSelectorState.Visible });

            await SelectLocation(location);

            await FinalLoginBtn.WaitForAsync();

            await ClickFinalLogin();


            // Wait for app load
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);


            // Wait dashboard visible
            await _page.Locator(".page-title-right")
               .WaitForAsync(new()
               {
                   State = WaitForSelectorState.Visible,
                   Timeout = 60000
               });

            Console.WriteLine("Dashboard loaded");


        }
    }
}

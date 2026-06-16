using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Playwright;
using System.Threading.Tasks;

namespace TestAutomation.Pages
{
    public class DashboardPage
    {
        private readonly IPage _page;

        public DashboardPage(IPage page)
        {
            _page = page;
        }

        // Locator
        private ILocator DashboardHeader =>
            _page.Locator(".page-title-box h4");

        // Validation
        public async Task<bool> IsDashboardVisible()
        {
            await DashboardHeader.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 30000
            });

            return await DashboardHeader.IsVisibleAsync();
        }
    }
}

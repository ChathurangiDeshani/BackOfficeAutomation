using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestAutomation.Pages
{
    public class SupplierTypePage
    {

        private readonly IPage _page;

        public SupplierTypePage(IPage page)
        {
            _page = page;
        }

        // Locators
        private ILocator CodeInput => _page.Locator("#");
        private ILocator DescriptionInput => _page.Locator("#txtDescription");
        private ILocator ActiveToggle => _page.Locator("input[type='checkbox']");
        private ILocator SaveButton => _page.GetByRole(AriaRole.Button, new() { Name = "Save" });
        private ILocator SuccessMessage => _page.Locator(".alert-success");
    }
}

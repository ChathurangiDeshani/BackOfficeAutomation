using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestAutomation.Pages
{
    public class GoodReceivedNotePage
    {

        private readonly IPage _page;
        public GoodReceivedNotePage(IPage page)
        {
            _page = page;
        }

        //define Locators for search
        private ILocator SearchBox =>
            _page.Locator("#searchInput");

        private ILocator GoodReceiveNoteOption =>
            _page.GetByText("GOODS RECEIVED NOTE(GRN)");

        private ILocator SupplierSearchBox =>
            _page.Locator("input#txtSupplierSearch");

        private ILocator SupplierOption(string supplierName) =>
            _page.Locator($"text={supplierName}");

        private ILocator GRNHeader =>
            _page.GetByRole(
                AriaRole.Heading,
                new() { Name = "GOODS RECEIVED NOTE (GRN)" });

        private ILocator SupplierSearchButton =>
            _page.Locator(".mb-4-sm.mb-1.row .btn-sm.btn.btn-success");

        private ILocator QtyInput =>
            _page.Locator("#DET_UNITQTY0");

        private ILocator SaveButton =>
            _page.GetByRole(AriaRole.Button, new() { Name = "Save" });


        private ILocator ProcessDocumentMessage =>
            _page.GetByText("Do you wish to process this document ?");

        private ILocator PrintDocumentMessage =>
            _page.GetByText("Do you wish to print this document");

        private ILocator NoButton =>
            _page.GetByRole(AriaRole.Button, new() { Name = "No" });

        private ILocator PendingApprovalsModalTitle =>
            _page.Locator("#myExtraLargeModalLabel");

        private ILocator OkButton =>
            _page.Locator("button.btn.btn-primary", new()
            {
                HasText = "OK"
            });

        private ILocator SuccessMessage =>
            _page.Locator(".alert-success");

    }
}

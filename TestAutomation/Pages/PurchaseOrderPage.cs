using Microsoft.Playwright;


namespace TestAutomation.Pages
{
    public class PurchaseOrderPage
    {
        private readonly IPage _page;
        public PurchaseOrderPage(IPage page)
        {
            _page = page;
        }

        //Locators for search
        private ILocator SearchBox =>
            _page.Locator("#searchInput");
        private ILocator PurchaseOrderOption =>
            _page.GetByText("Purchase Order (PO)");
        private ILocator SupplierSearchBox =>
            _page.Locator("input#txtSupplierSearch"); // if exists
        private ILocator SupplierOption(string supplierName) =>
            _page.Locator($"text={supplierName}");
        private ILocator POHeader =>
            _page.GetByRole(
                AriaRole.Heading,
                new() { Name = "PURCHASE ORDER (PO)" });
        private ILocator SupplierSearchButton =>
             _page.Locator(".mb-4-sm.mb-1.row .btn-sm.btn.btn-success");
        private ILocator SupplierInput =>
            _page.Locator("#txtSupplier");

        private ILocator DeliveryDateInput =>
            _page.Locator("#txtValidFromDate");

        private ILocator DetailsTab =>
            _page.Locator(".nav-link", new() { HasText = "Details" });

        private ILocator ProductCode =>
            _page.Locator("#DET_PROCODE0");

       private ILocator QtyInput =>
            _page.Locator("#DET_UNITQTY0");
        private ILocator SaveButton =>
            _page.GetByRole(AriaRole.Button, new() { Name = "Save" });

        private ILocator PermissionModal =>
            _page.Locator(".modal-content.app-modal__content");

        private ILocator AuthUsername =>
            _page.GetByPlaceholder("Enter username");

        private ILocator AuthPassword =>
            _page.GetByPlaceholder("Enter password");
        private ILocator AuthorizeButton =>
            _page.GetByRole(AriaRole.Button, new() { Name="Authorize"});
        private ILocator AlertModal =>
            _page.Locator(".dp-alert-modal__icon-wrap");

        private ILocator okButton =>
            _page.Locator("#okButton");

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

        public async Task SearchPO()
        {
            await SearchBox.FillAsync("PO");

            // Wait until filtered menu appears
            await PurchaseOrderOption.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            });
        }

        // Action
        public async Task OpenPurchaseOrder()
        {
            await PurchaseOrderOption.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible
            });

            await PurchaseOrderOption.ClickAsync();
        }

        public async Task EnterHeaderDetails(string supplier, string date)
        {
            //await SupplierInput.FillAsync(supplier);
            await DeliveryDateInput.FillAsync(date);
        }

        public async Task OpenDetailsTab()
        {
            await DetailsTab.ClickAsync();

            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        public async Task SelectSupplier(string supplierName)
        {
            // 1. Click search icon
            await SupplierSearchButton.ClickAsync();

            // 2. Wait modal to open
            await _page.WaitForTimeoutAsync(1000);

            // (Better if you have modal locator)
            await _page.Locator(".modal").WaitForAsync();

            // 3. If search box exists, type supplier
            if (await SupplierSearchBox.IsVisibleAsync())
            {
                await SupplierSearchBox.FillAsync(supplierName);
            }

            // 4. Select supplier from list
            var option = SupplierOption(supplierName);

            await option.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            });

            await option.ClickAsync();
        }

        public async Task EnterItemDetails(string productCode, string qty)
        {
            await ProductCode.FillAsync(productCode);
            //await QtyInput.FillAsync(qty);

            await QtyInput.ClickAsync();
            await QtyInput.FillAsync("");
            await QtyInput.PressSequentiallyAsync(qty);
            await _page.Keyboard.PressAsync("Tab");

        }

        public async Task ClickSave()
        {

            // wait for Save button to be ready
            await SaveButton.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            });

            await SaveButton.ClickAsync();
            await _page.ScreenshotAsync(new() { Path = @$"Screenshots/after_save_click.png", FullPage = true });

            Console.WriteLine($"Screenshot saved");

            // Wait for modal
            await PermissionModal.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 10000
            });

            Console.WriteLine("modal opened");

            //Enter the Username
            await AuthUsername.ClickAsync();
            await AuthUsername.FillAsync("ADMIN");

            //Enter the Password
            await AuthPassword.ClickAsync();
            await AuthPassword.FillAsync("myPOS@123");

            //Click Authorize Button
            await AuthorizeButton.ClickAsync();

            await AlertModal.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 60000
            });

            await _page.ScreenshotAsync(new()
            {
                Path = "Screenshots/after_authorize.png",
                FullPage = true
            });

            //Click on the Save Button
            await okButton.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 60000
            });

            await okButton.ClickAsync();

            await ProcessDocumentMessage.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 20000
            });

            Console.WriteLine("Process document popup opened");

            // Process document confirmation
            await okButton.ClickAsync();

            await PrintDocumentMessage.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 20000
            });

            Console.WriteLine("Print document popup opened");

            await NoButton.ClickAsync();

            await PendingApprovalsModalTitle.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15000
            });

            Console.WriteLine("Pending Approvals modal opened");

            await OkButton.ClickAsync();
            //await _page.PauseAsync();
        }

        //Validation
        public async Task<bool> IsPOPageVisible()
        {
            await POHeader.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 20000
            });

            return await POHeader.IsVisibleAsync();
        }

        //newly
        public async Task<string> GetSuccessMessage()
        {
            await SuccessMessage.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 20000
            });

            return await SuccessMessage.InnerTextAsync();
        }

    }
}

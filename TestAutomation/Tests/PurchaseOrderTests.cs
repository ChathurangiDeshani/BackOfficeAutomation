using TestAutomation.Base;
using TestAutomation.Pages;
using TestAutomation.TestData;

namespace TestAutomation.Tests
{
    public class PurchaseOrderTests : BaseTest
    {
        [Test]
        [Ignore("Blocked due to development issue - PO save process defect")]
        public async Task Create_PO()
        {

            var loginPage = new LoginPage(page);
            var poPage = new PurchaseOrderPage(page);

            // Login
            await loginPage.GoToLoginPage();

            await loginPage.CompleteLogin(
                LoginData.Username,
                LoginData.Password,
                LoginData.Location);

            // Open PO
            await poPage.SearchPO();
            await poPage.OpenPurchaseOrder();

            // Header details
            await poPage.SelectSupplier("A V Global");

            await poPage.EnterHeaderDetails(
                "A V Global",
                "2026-05-18");

            // Details tab
            await poPage.OpenDetailsTab();

            // Item details
            await poPage.EnterItemDetails(
                "00000011",
                "5");

            // Save
            await poPage.ClickSave();

            //newly
            string message = await poPage.GetSuccessMessage();
            //newly
            Assert.That(
                message,
                Does.Contain("Successfully"),
                "Success message not displayed.");

        }
    }
}


using Microsoft.Playwright;
using NUnit.Framework;
using System.Threading.Tasks;
using TestAutomation.Pages;
using TestAutomation.TestData;
using TestAutomation.Base;
using static System.Net.Mime.MediaTypeNames;

namespace TestAutomation.Tests
{
    public class LoginTests : BaseTest
    {
        [Test]
        public async Task ValidLogin_EndToEnd()
        {
            var loginPage = new LoginPage(page);
            var dashboardPage = new DashboardPage(page);

            await loginPage.GoToLoginPage();
            await loginPage.CompleteLogin(LoginData.Username, LoginData.Password, LoginData.Location);

            Assert.IsTrue(await dashboardPage.IsDashboardVisible());

        }
    }
}

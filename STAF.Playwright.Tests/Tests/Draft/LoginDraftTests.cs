using STAF.Playwright.Framework;
using STAF.Playwright.Pages;

namespace STAF.Playwright
{
    /// <summary>
    /// ParaBank login case (Azure DevOps work item 31 / Jira SCRUM-31).
    /// Stays in Tests/Draft until you move it to Tests.
    /// </summary>
    [TestClass]
    public sealed class LoginDraftTests : BaseTest
    {
        [TestMethod]
        public async Task Login_ValidCredentials_ShowsAccountsOverview()
        {
            await Page.GotoAsync(ConfigManager.GetParameter("LoginUrl")!);

            LoginPage loginPage = new(Page, StafContext);
            await loginPage.VerifyLoginPageIsDisplayed();
            await loginPage.Login(
                ConfigManager.GetParameter("Username")!,
                ConfigManager.GetParameter("Password")!);
            await loginPage.VerifyAccountsOverviewIsDisplayed();
        }
    }
}

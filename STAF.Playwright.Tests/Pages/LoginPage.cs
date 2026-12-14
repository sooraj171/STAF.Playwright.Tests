using Microsoft.Playwright;
using STAF.Playwright.Framework;
using STAF.Playwright.Framework.Core;

namespace STAF.Playwright.Pages
{
    public class LoginPage : BasePage
    {
        private readonly IStafTestContext _testContext;

        public LoginPage(IPage page, TestContext testContext) : base(page, testContext)
        {
            _testContext = new STAF.Playwright.Framework.Runners.MSTest.MsTestContextAdapter(testContext);
        }

        /// <summary>STAF 3.0 multi-runner constructor.</summary>
        public LoginPage(IPage page, IStafTestContext testContext) : base(page, testContext)
        {
            _testContext = testContext;
        }

        #region elements
        public ILocator UsernameInput => Page.Locator(UsernameSelector);
        public ILocator PasswordInput => Page.Locator(PasswordSelector);
        public ILocator LoginButton => Page.Locator(LoginButtonSelector);
        public ILocator AccountsOverviewHeading => Page.GetByRole(AriaRole.Heading, new() { Name = "Accounts Overview", Exact = true });

        private const string UsernameSelector = "input[name='username']";
        private const string PasswordSelector = "input[name='password']";
        private const string LoginButtonSelector = "input[type='submit'][value='Log In']";
        #endregion

        public async Task VerifyLoginPageIsDisplayed()
        {
            if (await WaitForElementVisibleAsync(UsernameInput, 15000))
            {
                await ReportResult.ReportResultPass(Page, _testContext, "Login Page", "Login form is displayed.");
            }
            else
            {
                await ReportResult.ReportResultFail(Page, _testContext, "Login Page", "Login form was not displayed.");
                Assert.Fail("Login form was not displayed.");
            }
        }

        public async Task Login(string username, string password)
        {
            await EnterTextAsync(UsernameSelector, username, "Enter username");
            await EnterTextAsync(PasswordSelector, password, "Enter password");
            await ClickAsync(LoginButtonSelector, "Submit login");
        }

        public async Task VerifyAccountsOverviewIsDisplayed()
        {
            if (await WaitForElementVisibleAsync(AccountsOverviewHeading, 15000))
            {
                await ReportResult.ReportResultPass(Page, _testContext, "Accounts Overview", "Accounts Overview is displayed.");
            }
            else
            {
                await ReportResult.ReportResultFail(Page, _testContext, "Accounts Overview", "Accounts Overview was not displayed.");
                Assert.Fail("Accounts Overview was not displayed.");
            }
        }
    }
}

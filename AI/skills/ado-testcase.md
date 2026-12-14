# Skill: Azure DevOps or Jira test case → draft UI test

Play the case in the browser, then save a **STAF.Playwright** test. The test inherits `BaseTest`. The page inherits `BasePage`. The new test stays in `STAF.Playwright.Tests/Tests/Draft/` until the user moves it into `Tests/`.

Follow [ui-testing.md](ui-testing.md) for the page and the test. Tool names, the work-item REST shape, the steps XML, and the Jira search call are in [ado-testcase-reference.md](ado-testcase-reference.md).

## Ask before any tracker call

Stop and confirm sign-in. Do not call Azure DevOps or Jira until the user has chosen it.

**Azure DevOps**

1. **Integrated sign-in** — the `azure-devops` MCP server (`MCPAgent/AzureDevOps/AzureDevOps.Mcp.Server.exe`) with `-a interactive`. Organization comes from the user (example: `soorajram`). They complete the Microsoft prompt.
2. **PAT** — read `STAF.Playwright.Tests/ado.local.json` (gitignored). If that file is missing, ask the user to copy `STAF.Playwright.Tests/ado.local.example.json` and fill `pat`. Do not read `ado.local.json` from any other repo.

**Jira Cloud**

Read `STAF.Playwright.Tests/jira.local.json` (gitignored). Jira Cloud needs the site, the Atlassian account email, and an API token. A token alone is not enough. Jira Cloud uses Basic auth with `email:token`. If the file is missing, ask the user to copy `STAF.Playwright.Tests/jira.local.example.json` and fill `email` and `token`.

If they paste a secret in chat, write it only to the matching `*.local.json` and do not repeat it. Never put a secret in source, runsettings, the README, or the reply.

## Checklist

```
- [ ] Tracker and auth recorded (Azure interactive, Azure PAT, or Jira email + API token)
- [ ] Test case loaded (title, steps, expected results)
- [ ] App URL known from the steps or from ConfigManager
- [ ] Every step played; each expected result matched
- [ ] Page and Draft test saved
- [ ] dotnet test for that method passed
- [ ] User told the draft path; file left in Draft
```

## 1. Load the test case

Need the work item id and project. From a URL such as `https://dev.azure.com/{org}/{project}/_workitems/edit/{id}`, read org, project, and id.

**Azure DevOps:** when `azure-devops` is connected, call `wit_work_item` with `action: get`, `expand: all`. Otherwise GET the work item with the REST call in [ado-testcase-reference.md](ado-testcase-reference.md). Read `System.Title` and `Microsoft.VSTS.TCM.Steps`. Each step has two `parameterizedString` values: action, then expected result. Strip HTML.

Known sample, no secret: org `soorajram`, project `NUnitTestProject`, work item **31**, title “Verify User is able to login successfully”. Steps: open the ParaBank URL and see the login form; enter the sample account and submit; Accounts Overview is displayed. The URL and account in this repo are `LoginUrl`, `Username`, and `Password` in `testsetting.runsettings`.

**Jira:** confirm the account with `GET {site}/rest/api/3/myself`. When the project key is unknown, list projects with `GET {site}/rest/api/3/project/search`. Search with `GET {site}/rest/api/3/search/jql`. Read `summary`, `issuetype`, and `description`. Description is Atlassian document JSON; walk the text nodes in order. Lines under Step headings are actions. Lines that start with “Expected” are expected results. If the issue has Xray or Zephyr step fields, use those instead. If the search finds nothing, ask before creating an issue, unless the user already said to create it.

Known sample: site `https://sooraj171.atlassian.net`, one software project **Test Project Team** (key `SCRUM`), team-managed. Issue types are Epic, Feature, Task, and Subtask. There is no Test type. **SCRUM-31** already exists (`https://sooraj171.atlassian.net/browse/SCRUM-31`). It is a Task labeled `test-case` with the same three steps in the description. Read it. Do not create a second issue.

Take the application URL from the steps or from `ConfigManager`. If neither names one, ask.

## 2. Play the steps

Use the `playwright-csharp` server shipped in this repo (`MCPAgent/PlaywrightCSharpMcp.exe`, `.cursor/mcp.json`): `browser_navigate`, `browser_snapshot`, `browser_click`, `browser_type`, and the other tools in [ado-testcase-reference.md](ado-testcase-reference.md). If that server is not connected, play the steps with the IDE browser and say so.

For each step:

1. `browser_snapshot`
2. Perform the action
3. Snapshot again and check the expected result
4. Record a stable locator (id, role, accessible name, or short CSS)

On a mismatch, fix the action once from the new snapshot. If it still fails, stop and report the step number, what the page showed, and what the case expected. Do not write the test for a flow that did not pass.

## 3. Save Playwright code

Save only after the live steps match the expected results.

| Piece | Where | Rule |
|-------|--------|------|
| Page | `STAF.Playwright.Tests/Pages/{Screen}Page.cs` | `BasePage`. Reuse an existing page when the screen is already there. `ILocator` properties. `WaitForElementVisibleAsync`, `EnterTextAsync`, `PressAsync`, `ClickAsync`, `ReportResult` |
| Test | `STAF.Playwright.Tests/Tests/Draft/{Feature}DraftTests.cs` | `BaseTest`. `async Task`. Thin method: open the configured URL, then page methods only |

```csharp
namespace STAF.Playwright
{
    [TestClass]
    public sealed class FeatureDraftTests : BaseTest
    {
        [TestMethod]
        public async Task Feature_Scenario_Expected()
        {
            await Page.GotoAsync(ConfigManager.GetParameter("LoginUrl")!);
            var page = new FeaturePage(Page, StafContext);
            await page.CompleteTheCaseAsync();
        }
    }
}
```

URLs and accounts come from `ConfigManager.GetParameter` (`testsetting.runsettings` or `testdata.json`). No secrets in source.

## 4. Run locally

```powershell
dotnet test --filter "FullyQualifiedName~STAF.Playwright.FeatureDraftTests.Feature_Scenario_Expected" --settings STAF.Playwright.Tests/testsetting.runsettings
```

If it fails, fix the page or test and run that filter again. Leave the file in `Tests/Draft/`. Tell the user the path and that they can move it into `Tests/` after they accept it. Do not move it yourself.

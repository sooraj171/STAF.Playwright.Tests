# Test cases from Azure DevOps or Jira

Ask the agent to turn a test case into a STAF.Playwright UI test. Setup for clone and `dotnet test` is in [Getting started](../getting-started/README.md). The short overview is the [project README](../../README.md).

## What happens

1. You paste an Azure DevOps work item or a Jira issue.
2. The agent asks how to sign in, then reads the title, the steps, and the expected results.
3. It plays those steps in the browser.
4. It saves a draft test that inherits `BaseTest` and calls page methods.
5. You run that test. When you accept it, move the file from `STAF.Playwright.Tests/Tests/Draft/` to `STAF.Playwright.Tests/Tests/`.

The Cursor skill is [staf-ado-testcase](../../.cursor/skills/staf-ado-testcase/SKILL.md). Canonical steps: [AI/skills/ado-testcase.md](../../AI/skills/ado-testcase.md). REST shapes and MCP tool names: [AI/skills/ado-testcase-reference.md](../../AI/skills/ado-testcase-reference.md).

## Examples already in the trackers

| Tracker | Case | Steps live in |
|---------|------|----------------|
| Azure DevOps | [Work item 31](https://dev.azure.com/soorajram/NUnitTestProject/_workitems/edit/31), org `soorajram`, project `NUnitTestProject`, title “Verify User is able to login successfully” | Test Case step field (action, then expected result) |
| Jira Cloud | [SCRUM-31](https://sooraj171.atlassian.net/browse/SCRUM-31) on `https://sooraj171.atlassian.net` | Issue description |

SCRUM-31 is in project **Test Project Team** (key `SCRUM`). That project is team-managed. Its types are Epic, Feature, Task, and Subtask, so the case is a Task labeled `test-case`. There is no Test issue type. The description has the same ParaBank steps: open the site, sign in, and confirm Accounts Overview. Read that issue. Do not create a second one.

The URL and the sample account are parameters in `STAF.Playwright.Tests/testsetting.runsettings`: `LoginUrl`, `Username`, and `Password`. The draft reads them with `ConfigManager.GetParameter`. `BaseUrl` stays the Google sample.

The matching draft is `STAF.Playwright.Tests/Tests/Draft/LoginDraftTests.cs`. It uses `LoginPage`.

```bash
dotnet test --filter "FullyQualifiedName~STAF.Playwright.LoginDraftTests.Login_ValidCredentials_ShowsAccountsOverview" --settings STAF.Playwright.Tests/testsetting.runsettings
```

## Sign-in

The agent asks how to sign in before any tracker call. Keep tokens in the local file only. Those files are gitignored. The example files have empty secret fields.

| Tracker | Copy from | Save as | Fill in |
|---------|-----------|---------|---------|
| Azure DevOps | `STAF.Playwright.Tests/ado.local.example.json` | `STAF.Playwright.Tests/ado.local.json` | `organization`, `project`, `auth` (`pat` or `interactive`), `pat` |
| Jira Cloud | `STAF.Playwright.Tests/jira.local.example.json` | `STAF.Playwright.Tests/jira.local.json` | `site`, `email`, `token`, `project` |

```powershell
Copy-Item STAF.Playwright.Tests\ado.local.example.json STAF.Playwright.Tests\ado.local.json
Copy-Item STAF.Playwright.Tests\jira.local.example.json STAF.Playwright.Tests\jira.local.json
```

Azure DevOps can use a personal access token in `ado.local.json`, or integrated sign-in through the **azure-devops** MCP server (`-a interactive`). See [Getting started — MCP servers](../getting-started/README.md#using-mcp-servers).

Jira Cloud needs the site, the Atlassian account email, and an API token from [Atlassian account security](https://id.atlassian.com/manage-profile/security/api-tokens). A token alone is not enough. Jira Cloud uses Basic auth with that email and token. Create the token while signed in to the site you put in `site`.

If a local file is missing, copy the example and fill it. Do not borrow credential files from another repository.

## Browser used to play the steps

Playback uses the **playwright-csharp** MCP server shipped in this repo: `MCPAgent/PlaywrightCSharpMcp.exe`, configured in `.cursor/mcp.json`. Tools include `browser_navigate`, `browser_snapshot`, `browser_click`, and `browser_type`. When that server is not connected, the agent can play the steps in the IDE browser and still save the Playwright test.

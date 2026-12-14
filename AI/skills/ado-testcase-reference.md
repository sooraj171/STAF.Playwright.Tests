# Azure DevOps, Jira, and Playwright MCP reference

Used by [ado-testcase.md](ado-testcase.md). Locator mapping for saved code is `ILocator` / short CSS on a `BasePage`, not Selenium `By`.

## Work item REST (PAT)

```http
GET https://dev.azure.com/{org}/{project}/_apis/wit/workitems/{id}?$expand=All&api-version=7.1
Authorization: Basic base64(":" + pat)
```

`Microsoft.VSTS.TCM.Steps` is XML. Each `step` has two `parameterizedString` nodes: action, then expected result. Strip HTML before playing the step.

```xml
<steps id="0" last="3">
  <step id="1" type="ActionStep">
    <parameterizedString isformatted="true">Open the application home page</parameterizedString>
    <parameterizedString isformatted="true">The login form is displayed</parameterizedString>
  </step>
  <step id="2" type="ActionStep">
    <parameterizedString isformatted="true">Enter the username and password and submit</parameterizedString>
    <parameterizedString isformatted="true">Accounts Overview is displayed</parameterizedString>
  </step>
</steps>
```

Fields to read: `System.Title`, `System.WorkItemType`, `System.Description`, `Microsoft.VSTS.TCM.Steps`.

## Azure DevOps MCP

Server: `azure-devops`. Tool: `wit_work_item`.

| Arg | Example |
|-----|---------|
| `action` | `get` |
| `id` | `31` |
| `project` | `NUnitTestProject` |
| `expand` | `all` |

Auth flags on `AzureDevOps.Mcp.Server.exe`: `-a interactive`, `-a pat` (env `PERSONAL_ACCESS_TOKEN`), or `-a envvar` (env `ADO_MCP_AUTH_TOKEN`). This repo’s `.cursor/mcp.json` starts the server with `-a envvar`. Set `ado_mcp_project` to the project name.

Local file `STAF.Playwright.Tests/ado.local.json` (gitignored; copy from `ado.local.example.json`):

```json
{
  "organization": "soorajram",
  "project": "NUnitTestProject",
  "auth": "pat",
  "pat": ""
}
```

`auth` is `pat` or `interactive`. Leave `pat` empty in the example. Never commit the filled file.

## Jira Cloud

Local file `STAF.Playwright.Tests/jira.local.json` (gitignored; copy from `jira.local.example.json`):

```json
{
  "site": "https://sooraj171.atlassian.net",
  "email": "",
  "token": "",
  "project": "SCRUM"
}
```

Basic auth is `base64(email + ":" + token)`. A token without the account email is not enough.

```http
GET {site}/rest/api/3/myself
Authorization: Basic base64(email + ":" + token)
Accept: application/json
```

When the project key is unknown:

```http
GET {site}/rest/api/3/project/search
```

Search (Jira Cloud `search/jql`):

```http
GET {site}/rest/api/3/search/jql?jql={jql}&fields=summary,description,issuetype,status
```

Example JQL: `summary ~ "Verify User is able to login successfully"`. When `project` is set, add `AND project = SCRUM`.

`description` is Atlassian document JSON. Walk each text node in order. Lines under Step headings are actions. Lines that start with “Expected” are expected results. Prefer Xray or Zephyr step fields when the issue has them.

This site has one software project: name “Test Project Team”, key `SCRUM`, team-managed. Issue types are Epic, Feature, Task, and Subtask. There is no Test type. SCRUM-31 is the existing Task labeled `test-case`. Do not create another issue for that case.

## Playwright MCP

Server: `playwright-csharp`. Executable in this repo: `MCPAgent/PlaywrightCSharpMcp.exe`.

| Tool | Use |
|------|-----|
| `browser_navigate` | Open the application URL |
| `browser_snapshot` | Read the page before and after each step |
| `browser_click` | Click a control from the snapshot |
| `browser_type` | Type into a field |
| `browser_fill_form` | Fill several fields |
| `browser_select_option` | Choose a dropdown value |
| `browser_press_key` | Keyboard |
| `browser_check` / `browser_uncheck` | Checkbox or radio |
| `browser_take_screenshot` | Evidence when a step is unclear |
| `browser_close` | Close the browser when the case is finished |

Map snapshot targets to an id, a role plus accessible name, or a short CSS selector on the page class. Keep XPath short and only when those are not available.

If `playwright-csharp` is not connected, play the same steps with the IDE browser and say so in the result. The saved test still uses `BaseTest` and `BasePage`.

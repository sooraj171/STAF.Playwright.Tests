# Getting started

Clone the repo, run the sample tests, and open the HTML report. Return to the [project README](../../README.md) for the short download-and-ask path. Turning a work item into a draft UI test is in [Test cases from Azure DevOps or Jira](../test-cases/README.md).

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Chrome or Edge** (or another Chromium-based browser). This project uses the browser already on your machine. You do not need to run `playwright.ps1 install`.
- Visual Studio, VS Code with the C# Dev Kit, or Cursor — optional, for authoring

If you later switch configuration to Playwright’s bundled Chromium, Firefox, or WebKit, see [Playwright browsers](https://playwright.dev/dotnet/docs/browsers).

## Run the samples

```bash
git clone https://github.com/sooraj171/STAF.Playwright.Tests.git
cd STAF.Playwright.Tests
dotnet test --settings STAF.Playwright.Tests/testsetting.runsettings
```

`dotnet test` restores and builds first. From the test project folder:

```bash
cd STAF.Playwright.Tests
dotnet test --settings testsetting.runsettings
```

Run one test:

```bash
dotnet test --settings STAF.Playwright.Tests/testsetting.runsettings --filter "FullyQualifiedName~STAF.Playwright.Test1.TestMethod1"
```

URLs, browser, and the ParaBank sample account are in `STAF.Playwright.Tests/testsetting.runsettings` (`BaseUrl`, `LoginUrl`, `Username`, `Password`, `ApiBaseUrl`, `Browser`, `Headless`, `Environment`). Optional structured data is in `testdata.json`. Override any parameter with the `STAF_` prefix (for example `STAF_BaseUrl`, `STAF_Headless=true`).

After a run, open `STAF.Playwright.Tests/bin/Debug/net10.0/TestResults`. Each test has an HTML report, and the assembly summary is `ResultTemplateFinal.html`. Screenshots are stored there on failure.

## What the samples cover

| Area | Examples |
|------|----------|
| UI tests | `Test1` with `GooglePage` (`BaseTest`, `BasePage`, `ReportResult`) |
| Draft UI tests | `Tests/Draft/LoginDraftTests.cs` — ParaBank login, left in Draft until you accept it |
| API tests | `ApiTests` (`TestBaseAPI`, `ApiClient`, `ReportResultAPI`) — JSONPlaceholder GET |
| Contract tests | `ContractTests` (`OpenApiContractTestBase`) and `OpenAPI/placeholder.json` |
| Excel | `ExcelDriverSampleTests` (`ExcelDriver` create, read, compare) |
| Reporting | Per-test HTML plus `ResultTemplateFinal.html` |

## Layout

```
STAF.Playwright.Tests/
├── STAF.Playwright.Tests/   Pages, Tests, OpenAPI, runsettings
├── docs/                    Guides, including this page
├── AI/                      Canonical skills and instructions
├── QA/                      Orchestrator reports under work-items/
├── MCPAgent/                playwright-csharp and azure-devops MCP servers
├── .cursor/skills/          Cursor skill stubs (point at AI/)
└── .github/                 Copilot instructions and Visual Studio agents
```

| Path | Purpose |
|------|---------|
| `STAF.Playwright.Tests.sln` | Solution |
| `STAF.Playwright.Tests/AssemblyInit.cs` | Assembly init/cleanup; delegates to the framework for the final HTML report |
| `STAF.Playwright.Tests/Tests/Test1.cs` | UI sample inheriting `BaseTest` |
| `STAF.Playwright.Tests/Tests/ApiTests.cs` | API sample |
| `STAF.Playwright.Tests/Tests/ContractTests.cs` | OpenAPI contract tests |
| `STAF.Playwright.Tests/Tests/Excel/ExcelDriverSampleTests.cs` | ExcelDriver samples |
| `STAF.Playwright.Tests/Tests/Draft/` | UI tests generated from Azure DevOps or Jira, waiting for review |
| `STAF.Playwright.Tests/Pages/GooglePage.cs` | Sample page object inheriting `BasePage` |
| `STAF.Playwright.Tests/Pages/LoginPage.cs` | ParaBank login page used by the draft test |
| `STAF.Playwright.Tests/OpenAPI/placeholder.json` | OpenAPI spec for contract tests |
| `STAF.Playwright.Tests/testsetting.runsettings` | `BaseUrl`, `ApiBaseUrl`, `LoginUrl`, `Browser`, `Headless`, `Environment` |
| `STAF.Playwright.Tests/testdata.json` | Optional test data by environment |
| `AGENTS.md` | Cross-tool AI entry |
| `AI/instructions/` | Persona, generation rules, debugging, QA orchestrator, quick start |
| `AI/skills/` | Canonical per-topic skills |
| `QA/` | Orchestrator outputs: `work-items/{Provider}-{Id}/` |
| `.github/agents/` | Visual Studio Copilot custom agents |
| `.cursor/skills/` | Cursor skill stubs + [MASTER.md](../../.cursor/skills/MASTER.md) |
| `MCPAgent/` | Bundled MCP servers |

## Packages

`STAF.Playwright.Tests/STAF.Playwright.Tests.csproj` targets **net10.0**.

| Package | Version |
|---------|---------|
| STAF.Playwright | 3.0.2 |
| Microsoft.NET.Test.Sdk | 18.8.1 |
| MSTest | 4.3.3 |

Install the framework in another project with `dotnet add package STAF.Playwright`. Source: [sooraj171/STAF.Playwright](https://github.com/sooraj171/STAF.Playwright). NuGet: [STAF.Playwright](https://www.nuget.org/packages/STAF.Playwright).

## Configuration

- **Run settings** — `BaseUrl`, `ApiBaseUrl`, `LoginUrl`, `Browser` (Chrome, Firefox, Edge, Webkit), `Headless`, `Environment`, `Username`, `Password`.
- **Environment variables** — `STAF_` prefix overrides a parameter.
- **Test data** — `testdata.json` and optional `testdata.{Environment}.json`, via `ConfigManager.GetTestData(environment, section, key)`.

Tracker tokens do not belong in runsettings. See [Test cases](../test-cases/README.md).

## Using MCP servers

This repository includes MCP servers under **`MCPAgent/`** so assistants in **Cursor**, **VS Code**, or **Visual Studio** can author tests and, optionally, fetch Azure DevOps work items.

| Server | Path | Purpose | Setup |
|--------|------|---------|--------|
| **Playwright C#** | `MCPAgent/PlaywrightCSharpMcp.exe` | Browser inspection and playback while authoring UI tests | Ready after clone — enable in your editor |
| **Azure DevOps** | `MCPAgent/AzureDevOps/AzureDevOps.Mcp.Server.exe` | Fetch work items | Org / project / team + sign-in (below) |

| Editor | File |
|--------|------|
| **Cursor** | [`.cursor/mcp.json`](../../.cursor/mcp.json) |
| **VS Code** | [`.vscode/mcp.json`](../../.vscode/mcp.json) |
| **Visual Studio** | [`.mcp.json`](../../.mcp.json) |

Reference template: [`MCPAgent/AzureDevOps/mcp-config.example.json`](../../MCPAgent/AzureDevOps/mcp-config.example.json).

Open the **repository root** as the workspace.

### Playwright C# MCP

No credentials required.

1. **Cursor** — enable **playwright-csharp** in MCP settings.
2. **VS Code** — trust the server, then enable **playwrightCsharp** tools in Copilot Chat agent mode.
3. **Visual Studio** — Copilot Chat → Agent mode → enable **playwrightCsharp**. If the server does not start, set `"command"` in `.mcp.json` to the full path of `MCPAgent/PlaywrightCSharpMcp.exe`.

The test-case skill plays steps with this server (`browser_navigate`, `browser_snapshot`, `browser_click`, `browser_type`). Details: [Test cases](../test-cases/README.md).

### Azure DevOps MCP

Use this when you want a live work item instead of a paste. The test-case skill asks which sign-in to use before it calls the tracker.

#### Personal access token

1. In Azure DevOps open **User settings → Personal access tokens → New Token**.
2. Choose the organization you will query.
3. Set an expiration you are comfortable with.
4. Grant at least **Work Items — Read**. **Project and Team — Read** is useful. **Code — Read** is optional.
5. Copy the token once. Azure DevOps shows it only once.

Official guide: [Use personal access tokens](https://learn.microsoft.com/en-us/azure/devops/organizations/accounts/use-personal-access-tokens-to-authenticate).

Never commit a real PAT. For the test-case workflow, put it in gitignored `STAF.Playwright.Tests/ado.local.json` (copy `ado.local.example.json`). The committed `.cursor/mcp.json` keeps a placeholder. Rotate a token that was shared or committed.

#### Server arguments

```text
AzureDevOps.Mcp.Server.exe <organization> -a envvar -d all
```

| Setting | Where it goes | Example |
|---------|----------------|---------|
| **Organization** | First CLI argument (`https://dev.azure.com/{organization}`) | your org |
| **Auth mode** | `-a envvar` | Reads `ADO_MCP_AUTH_TOKEN` |
| **Tool domains** | `-d all` | Full ADO tool set |
| **Project** | Env `ado_mcp_project` | Your project name |
| **Team** | Env `ado_mcp_team` | Often `{Project} Team` |
| **PAT** | Env `ADO_MCP_AUTH_TOKEN` | Local machine only |

**Visual Studio (`.mcp.json`) and VS Code (`.vscode/mcp.json`)** prompt for organization and PAT via `inputs` (`ado_org`, `ado_pat`).

**Cursor (`.cursor/mcp.json`)**: set `args` to `["YOUR_ORG", "-a", "envvar", "-d", "all"]`, set `ADO_MCP_AUTH_TOKEN` only on your machine, set `ado_mcp_project` and `ado_mcp_team`, then reload MCP.

#### Auth alternatives

| Mode | Flag | When to use |
|------|------|-------------|
| Environment variable | `-a envvar` | PAT in `ADO_MCP_AUTH_TOKEN` |
| Interactive browser sign-in | `-a interactive` | Local setup without storing a PAT |
| Azure CLI | `-a azcli` | Machine already signed in with `az login` |
| PAT file for the test-case skill | `ado.local.json` | `auth` is `pat` or `interactive` |

#### Verify

1. Reload MCP servers.
2. Confirm **azure-devops** tools appear.
3. Ask to fetch a work item you can access, or run the QA Orchestrator (`@staf-qa-orchestrator` / skill `staf-qa-orchestrator`).

If ADO MCP is not configured, paste the work item. The orchestrator records that in `01-pbi-fetch.md`. Jira sign-in for the draft-test skill is the local `jira.local.json` file, documented on the [test-case page](../test-cases/README.md).

## AI agents and skills

Canonical rule text lives under [`AI/`](../../AI/). Cursor skills under [`.cursor/skills/`](../../.cursor/skills/) are stubs that point there.

**Start here:** [`AGENTS.md`](../../AGENTS.md) · Quick tasks: [`AI/instructions/QUICK_START.md`](../../AI/instructions/QUICK_START.md) · Setup by editor: [`AI/instructions/ai-setup.md`](../../AI/instructions/ai-setup.md)

### Visual Studio custom agents

| Agent | Handle | Use for |
|-------|--------|---------|
| **STAF UI Automation** | `@staf-ui-automation` | UI tests, page objects |
| **STAF API Automation** | `@staf-api-automation` | REST tests |
| **STAF Contract Automation** | `@staf-contract-automation` | OpenAPI contract tests |
| **STAF QA Orchestrator** | `@staf-qa-orchestrator` | PBI / work-item STLC reports under `QA/work-items/` |

### Cursor project skills

| Skill | Use for | Canonical file |
|-------|---------|----------------|
| `staf-ui-testing` | UI tests, page objects | [`AI/skills/ui-testing.md`](../../AI/skills/ui-testing.md) |
| `staf-api-testing` | API tests | [`AI/skills/api-testing.md`](../../AI/skills/api-testing.md) |
| `staf-framework-rules` | Layout, naming, parallel safety | [`AI/skills/framework-rules.md`](../../AI/skills/framework-rules.md) |
| `staf-reporting` | HTML step reports | [`AI/skills/reporting.md`](../../AI/skills/reporting.md) |
| `staf-test-data` | Runsettings, `testdata.json` | [`AI/skills/test-data.md`](../../AI/skills/test-data.md) |
| `staf-db-testing` | DB validation | [`AI/skills/db-testing.md`](../../AI/skills/db-testing.md) |
| `staf-qa-orchestrator` | Work-item / PBI QA cycle | [`AI/skills/qa-orchestrator.md`](../../AI/skills/qa-orchestrator.md) |
| `staf-ado-testcase` | Azure DevOps or Jira test case → draft UI test | [`AI/skills/ado-testcase.md`](../../AI/skills/ado-testcase.md) |
| `staf-ai-instructions` | Generation + debugging playbook | [`AI/instructions/`](../../AI/instructions/) |
| `staf-ai-context` | Which files to attach | [`AI/instructions/ai-setup.md`](../../AI/instructions/ai-setup.md) |

### Work-item QA orchestrator

| Doc | Purpose |
|-----|---------|
| [`AI/instructions/qa-orchestrator-lifecycle.md`](../../AI/instructions/qa-orchestrator-lifecycle.md) | Fetch → analysis → design → cases → optional code review → execution strategy → summary |
| [`AI/instructions/work-item-report-templates.md`](../../AI/instructions/work-item-report-templates.md) | Markdown skeletons |
| [`AI/skills/qa-orchestrator.md`](../../AI/skills/qa-orchestrator.md) | Skill entry |
| [`QA/README.md`](../../QA/README.md) | Where reports are written |

That lifecycle writes phase reports. It does not replace the draft UI test flow in [Test cases](../test-cases/README.md).

## AI-assisted automation (copy-paste prompts)

### Suggested bundles

- **UI automation:** VS → `@staf-ui-automation` · Cursor → `staf-ui-testing` · Attach `AI/skills/ui-testing.md` and `Pages/GooglePage.cs` or `Tests/Test1.cs`
- **API automation:** VS → `@staf-api-automation` · Cursor → `staf-api-testing` · Attach `AI/skills/api-testing.md` and `Tests/ApiTests.cs`
- **Contract tests:** VS → `@staf-contract-automation` · Attach `AI/skills/framework-rules.md` and `Tests/ContractTests.cs`
- **Azure DevOps or Jira test case:** Cursor → `staf-ado-testcase` · Attach `AI/skills/ado-testcase.md`
- **Work item / PBI (STLC reports):** VS → `@staf-qa-orchestrator` · Cursor → `staf-qa-orchestrator`
- **After a failure:** `AI/instructions/debugging-rules.md` plus the skill for the layer that failed

### New UI flow

```text
You are working in the STAF.Playwright.Tests repository. Follow AI/skills/ui-testing.md and Pages/GooglePage.cs.

Feature / user story:
[Describe the screen and what the user should achieve.]

Requirements:
- UI test class: inherit BaseTest; use ConfigManager for URLs (testsetting.runsettings).
- Page object: under Pages/, inherit BasePage; locators and interactions live there; use WaitForElementVisibleAsync, EnterTextAsync, PressAsync, ClickAsync, and ReportResult.
- The test method must call page methods only.
- Add MSTest assertions and reporting for important steps.

Deliver: page class as needed, test class, and any runsettings or testdata updates.
```

### New API tests

```text
Repository: STAF.Playwright.Tests. Follow AI/skills/api-testing.md and Tests/ApiTests.cs.

API scenario:
[Describe endpoints, methods, expected status codes, and body assertions.]

Requirements:
- Test class inherits TestBaseAPI; use ApiClient and ReportResultAPI.
- Base URL from ConfigManager GetParameter("ApiBaseUrl").
- Include a happy path and one negative or edge case when it applies.

Deliver: test class under Tests/, and any runsettings or testdata updates.
```

### OpenAPI / contract coverage

```text
STAF.Playwright.Tests repo. Follow AI/skills/framework-rules.md and Tests/ContractTests.cs.

Contract goal:
[Describe which API surface or spec to validate.]

Requirements:
- Use OpenApiContractTestBase; OpenApiSpecFolder points at specs under OpenAPI/.
- Use RunAllContractTestsAsync / AssertAllContractTestsPassed.

Deliver: test class and any OpenAPI JSON under OpenAPI/.
```

### Excel

```text
STAF.Playwright.Tests. Follow Tests/Excel/ExcelDriverSampleTests.cs.

Scenario:
[Describe create, read, or compare.]

Requirements:
- Use ExcelDriver from STAF.Playwright.Framework.Excel.
- Keep tests under Tests/Excel/.
- Use temp paths so parallel runs do not clash.
```

### Work item / PBI — full QA cycle

```text
STAF.Playwright.Tests repo. Follow AI/instructions/qa-orchestrator-lifecycle.md and AI/skills/qa-orchestrator.md.

Work item:
[ADO or Jira id or URL, or paste title, description, and acceptance criteria.]

Task: run the lifecycle and write one markdown file per phase under QA/work-items/{Provider}-{WorkItemId}/.
```

### Automate one test case

```text
Read this test case, play the steps, and save a draft Playwright test:
https://dev.azure.com/your-org/your-project/_workitems/edit/123
```

A Jira issue link works the same way. The agent asks how to sign in first. See [Test cases](../test-cases/README.md).

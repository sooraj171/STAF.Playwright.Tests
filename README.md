# STAF.Playwright.Tests

Sample project for the [STAF.Playwright](https://www.nuget.org/packages/STAF.Playwright) framework ([source](https://github.com/sooraj171/STAF.Playwright)).

**Tags:** `STAF` `STAF.Playwright` `Playwright` `C#` `MSTest` `.NET 10` `UI automation` `page object model` `API testing` `Azure DevOps` `Jira` `MCP` `AI test generation`

## Download and run

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and Chrome or Edge, then:

```bash
git clone https://github.com/sooraj171/STAF.Playwright.Tests.git
cd STAF.Playwright.Tests
dotnet test --settings STAF.Playwright.Tests/testsetting.runsettings
```

When the run finishes, open `STAF.Playwright.Tests/bin/Debug/net10.0/TestResults` for the HTML report (`ResultTemplateFinal.html`). Setup, packages, and the folder map are in [Getting started](docs/getting-started/README.md).

## Ask an assistant to write a test

Open this folder in Cursor, VS Code, or Visual Studio and ask in plain language. The assistant uses the page and test pattern already in the repo (`BaseTest`, `BasePage`, `ReportResult`).

| You ask | You get |
|---------|---------|
| Add a UI test for this screen | A `BaseTest` method that calls page methods |
| Add a page for this screen | A `BasePage` class with locators and actions |
| Add an API test for this endpoint | A `TestBaseAPI` test using `ApiClient` |
| Automate this Azure DevOps or Jira test case | A draft UI test in `STAF.Playwright.Tests/Tests/Draft/` |

ParaBank login, with no tracker sign-in:

```text
Add a ParaBank login test that opens the site, signs in with the account in testsetting.runsettings, and checks that Accounts Overview is displayed.
```

To start from a test case you already have, paste its link:

```text
Read this test case, play the steps, and save a draft Playwright test:
https://dev.azure.com/your-org/your-project/_workitems/edit/123
```

A Jira issue link works the same way. Sign-in and draft review are in [Test cases from Azure DevOps or Jira](docs/test-cases/README.md). Leave a draft in `Tests/Draft/` until you move that file into `STAF.Playwright.Tests/Tests/`.

## More guides

| Guide | Open it for |
|-------|-------------|
| [Getting started](docs/getting-started/README.md) | Prerequisites, reports, layout, packages, MCP servers |
| [Test cases from Azure DevOps or Jira](docs/test-cases/README.md) | Turning a work item into a draft UI test |
| [AI quick start](AI/instructions/QUICK_START.md) | Prompts for a page, a UI test, or an API test |
| [QA orchestrator](AI/instructions/qa-orchestrator-lifecycle.md) | PBI / work-item reports under `QA/work-items/` |
| [Agents](AGENTS.md) | Cursor, Copilot, and Visual Studio entry points |

Copy-paste prompts for UI, API, contract, and Excel tests are in [Getting started — AI-assisted automation](docs/getting-started/README.md#ai-assisted-automation-copy-paste-prompts).

## License

MIT License — Copyright © 2026 Sooraj Ramachandran. See [LICENSE.txt](LICENSE.txt).

- **Repository:** [GitHub – STAF.Playwright.Tests](https://github.com/sooraj171/STAF.Playwright.Tests)
- **Framework (NuGet):** [STAF.Playwright](https://www.nuget.org/packages/STAF.Playwright)
- **Framework source:** [sooraj171/STAF.Playwright](https://github.com/sooraj171/STAF.Playwright)

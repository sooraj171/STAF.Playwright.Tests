---
name: staf-ado-testcase
description: >-
  Reads an Azure DevOps work item or a Jira issue, plays every step in the
  browser, then saves a draft STAF.Playwright UI test under
  STAF.Playwright.Tests/Tests/Draft that inherits BaseTest. Use when the user
  pastes an Azure DevOps work item, a Jira issue or site, a test-case URL, or
  asks to automate a test case from Azure DevOps or Jira.
---

# Azure DevOps or Jira test case → draft UI test

**Canonical steps:** [AI/skills/ado-testcase.md](../../../AI/skills/ado-testcase.md)

REST shapes, the steps XML, the Jira search call, and Playwright MCP tool names: [AI/skills/ado-testcase-reference.md](../../../AI/skills/ado-testcase-reference.md)

Do not copy those steps into this file. Page and test code follow [AI/skills/ui-testing.md](../../../AI/skills/ui-testing.md) and `Pages/GooglePage.cs` / `Tests/Test1.cs`.

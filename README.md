# Dynamics 365 Business Central – QA Automation Framework

![Status](https://img.shields.io/badge/Status-In%20Development-orange)
![C%23](https://img.shields.io/badge/C%23-512BD4)
![.NET](https://img.shields.io/badge/.NET-9.0-512BD4)
![Playwright](https://img.shields.io/badge/Playwright-.NET-2EAD33)
![NUnit](https://img.shields.io/badge/Testing-NUnit-green)

**An independent QA automation project and practical learning resource for Microsoft Dynamics 365 Business Central.**

Developed by **Hocine Benbara** | [Professional portfolio – hocine.ca](https://hocine.ca)

## Overview

This project explores the design and progressive development of an end-to-end test automation framework for Microsoft Dynamics 365 Business Central using Playwright, C#, and NUnit.

It is intended to help QA engineers, software testers, and automation enthusiasts understand how to structure, implement, and maintain automated tests for enterprise web applications.

It also serves as a professional portfolio project demonstrating my approach to software quality, test automation, and continuous improvement.

> **Work in progress:** This repository is actively evolving. The current implementation focuses on authentication and session handling. Additional business scenarios and framework improvements are planned.

## Project objectives

- Provide a practical learning resource for QA professionals.
- Demonstrate end-to-end automation with Playwright and C#.
- Apply the Page Object Model (POM) design pattern.
- Build a maintainable, reusable, and scalable test architecture.
- Explore authentication with Microsoft Entra ID (formerly Azure AD).
- Provide visual test evidence and readable execution reports.
- Demonstrate skills relevant to Dynamics 365 consulting and enterprise QA, including opportunities at ERA Consulting.

## Technology stack

| Technology | Purpose |
| --- | --- |
| C# | Automation development |
| .NET 9 | Application and test runtime |
| Microsoft.Playwright.NUnit 1.64.1 | Browser automation and NUnit integration |
| NUnit 4.2.2 | Test execution and assertions |
| DotNetEnv 3.2.0 | Environment configuration |
| HTML / CSS | Custom test reporting |
| Microsoft Entra ID | Authentication under test |
| Dynamics 365 Business Central | Application under test |

## Current project structure

```text
ERA.D365.Tests.Playwright/
├── Pages/
│   ├── AzureADLoginPage.cs
│   └── TestReportGenerator.cs
├── Tests/
│   └── LoginTests.cs
├── reports/
│   └── test-report.html
├── screenshots/                 # Generated during execution
├── .env                         # Local configuration; never commit
├── ERA.D365.Tests.Playwright.csproj
└── README.md
```

### Architecture

- **Tests:** NUnit test scenarios, assertions, setup, and teardown.
- **Page objects:** Encapsulate authentication selectors and browser interactions.
- **Reporting:** Generates an HTML report containing the test outcome, duration, error details when applicable, and references to screenshots.
- **Configuration:** Loads environment-specific values using DotNetEnv.

The reporting component currently resides in `Pages/`; separating it into a dedicated reporting or utilities layer is a planned improvement.

## Getting started

### 1. Prerequisites

- Windows (the current output paths use Windows-style separators).
- .NET 9 SDK.
- PowerShell (`pwsh`).
- Git, if cloning the repository.
- Authorized access to a Dynamics 365 Business Central test or sandbox environment.
- A dedicated test account compatible with the organization's authentication policies.

### 2. Restore and build

Clone or download this repository from GitHub, open a terminal in the project directory, and run:

```powershell
dotnet restore
dotnet build
pwsh ./bin/Debug/net9.0/playwright.ps1 install chromium
```

### 3. Configure the environment

Create a `.env` file in the project root:

```dotenv
D365_URL=https://businesscentral.dynamics.com/<your-test-environment>
D365_USERNAME=your-test-account@example.com
D365_PASSWORD=your-test-password
```

Replace the placeholders with your authorized test environment and account. Never use production credentials or commit this file. The project copies `.env` to the build output, so build artifacts must also be treated as sensitive.

### 4. Run the tests

```powershell
dotnet test
```

Run only the authentication scenario:

```powershell
dotnet test --filter "FullyQualifiedName~Test_AzureAD_Login_And_Logout_Flow"
```

## Current test coverage

| ID | Scenario | Status |
| --- | --- | --- |
| AUTH-001 | Microsoft Entra ID login and session reset flow | Implemented – under refinement |

The existing test navigates to Business Central, enters credentials, handles the optional stay-signed-in prompt, checks the application URL, and captures a screenshot. It then requests logout, clears browser cookies, revisits the application, and checks that the sign-in field appears again.

**Important:** Because the current scenario explicitly clears cookies, it demonstrates session reset and return to the sign-in page rather than independently proving that application logout invalidates the session. Stronger authentication assertions and a dedicated logout test are planned.

MFA, Conditional Access, and other interactive authentication requirements may prevent unattended execution. Follow organizational security policies; do not bypass these controls.

## Test reports and evidence

The current implementation generates:

- `reports/test-report.html` — execution status, duration, errors, and screenshot references.
- `screenshots/01-login-success.png` — application after login.
- `screenshots/02-logout-success.png` — sign-in page after session reset.
- `screenshots/99-test-failed-debug.png` — debugging evidence when the test fails and screenshot capture succeeds.

Open the HTML report in a browser after execution. Keep the screenshots directory alongside the reports directory for the image references to work.

The current reporter supports one test result at a time and overwrites the previous report. Existing PNG screenshots are removed during test setup. Multi-test aggregation and execution history are planned.

## Learning guide for QA engineers

Suggested learning path:

1. Understand the test lifecycle in `Tests/LoginTests.cs`.
2. Explore locators and asynchronous browser interactions in `Pages/AzureADLoginPage.cs`.
3. Learn how configuration is separated from test logic using environment variables.
4. Review assertions, screenshots, and the custom HTML reporter.
5. Improve synchronization by replacing fixed waits with condition-based Playwright assertions.
6. Add independent business scenarios using reusable page objects and controlled test data.

Useful official resources:

- [Playwright for .NET](https://playwright.dev/dotnet/)
- [NUnit documentation](https://docs.nunit.org/)
- [Microsoft Dynamics 365 Business Central documentation](https://learn.microsoft.com/en-us/dynamics365/business-central/)

## Development roadmap

### Foundation

- [x] Initialize Playwright with C# and NUnit.
- [x] Implement an authentication page object.
- [x] Load configuration from environment variables.
- [x] Implement an initial authentication and session reset scenario.
- [x] Capture screenshots and generate an HTML report.
- [ ] Improve locators, synchronization, and authentication assertions.
- [ ] Validate application logout independently of cookie clearing.
- [ ] Separate configuration, reporting, and reusable utilities.

### Business process automation (planned)

- [ ] Customer creation, search, and modification.
- [ ] Vendor management.
- [ ] Item and inventory management.
- [ ] Sales orders and invoicing.
- [ ] Purchase orders.
- [ ] Role-based access and permissions.

### Framework maturity (planned)

- [ ] Data-driven testing and test data management.
- [ ] Multiple environment configuration.
- [ ] Playwright traces and improved failure diagnostics.
- [ ] Multi-test reporting and execution history.
- [ ] Test isolation and parallel execution.
- [ ] CI/CD integration, potentially with Azure DevOps or GitHub Actions.
- [ ] Expanded tutorials and QA best practices.

## Security and responsible use

Run this project only against environments you own or are authorized to test. Use dedicated test accounts and synthetic data. Before publishing, exclude secrets, build outputs, and unsanitized reports, screenshots, traces, or logs.

Recommended `.gitignore` entries:

```gitignore
.env
.env.*
!.env.example
bin/
obj/
.vs/
TestResults/
screenshots/
reports/
playwright-report/
*.user
```

Publish only separately reviewed and sanitized sample evidence. Do not disclose tenant identifiers, customer data, internal URLs, or credentials.

## Feedback and contributions

Feedback, suggestions, and discussions about QA automation, Playwright, C#, and enterprise testing are welcome through GitHub Issues.

## Author

**Hocine Benbara** — QA and Test Automation

Professional interests: software quality, end-to-end testing, automation framework design, and enterprise application testing.

Website and portfolio: **[hocine.ca](https://hocine.ca)**

## Disclaimer and licensing

This is an independent personal portfolio and educational project. It is not an official ERA Consulting or Microsoft project and does not imply affiliation, sponsorship, or endorsement. Microsoft, Dynamics 365, and Business Central are trademarks of their respective owners.

No license has been specified in the supplied project. A license should be selected and added before inviting code reuse or external contributions.

---

*Building reliable software through quality engineering, automation, and continuous learning.*




Inside that directory, you can run several commands:

  npx playwright test
    Runs the end-to-end tests.

  npx playwright test --ui
    Starts the interactive UI mode.

  npx playwright test --project=chromium
    Runs the tests only on Desktop Chrome.

  npx playwright test example
    Runs the tests in a specific file.

  npx playwright test --debug
    Runs the tests in debug mode.

  npx playwright codegen
    Auto generate tests with Codegen.

We suggest that you begin by typing:

    npx playwright test

And check out the following files:
  - .\e2e\example.spec.ts - Example end-to-end test
  - .\playwright.config.ts - Playwright Test configuration

Visit https://playwright.dev/docs/intro for more information.
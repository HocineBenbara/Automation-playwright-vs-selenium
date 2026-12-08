# ERA.D365.Tests.Playwright
Independent QA portfolio — Hocine Benbara | hocine.ca

.NET 9 / C# / NUnit / Playwright. Not affiliated with ERA or Microsoft.

## Setup (PowerShell)
```powershell
dotnet restore
dotnet build
pwsh ./bin/Debug/net9.0/playwright.ps1 install chromium
Copy-Item .env.example .env
dotnet test --filter "TestCategory=Unit"
dotnet test --settings playwright.runsettings --filter "TestCategory=Authentication"
dotnet test --settings playwright.runsettings --filter "TestCategory=Business"
```
For headless execution omit the settings file. For interactive debugging set `$env:PWDEBUG="1"` before running. No Node.js runner is needed.

## Configuration and safety
Fill `.env` with an authorized sandbox URL and dedicated test account. For business tests, configure a Microsoft Entra application with Business Central API permissions, admin consent and appropriate company permissions; set the tenant, client ID, secret, API URL and company GUID. Confirm manually that UI and API target the SAME tenant, sandbox and company. The URL guard is a heuristic, not proof of environment type. Set D365_ALLOW_MUTATION=true only after verification. Use English UI and a valid demo item. MFA must be respected. Do not commit secrets or artifacts.

## Coverage
TC001 login; TC002 logout without forced cookie clearing; TC003 customer creation; TC006 customer blocking; TC007–009 order creation, line entry and release (combined). TC004/005, unblock, shipping, invoicing and remaining modules are not implemented. No posting is attempted.

## Cleanup
Unique customer name is registered before creation. API deletion uses exact filter, single-record guard, GUID and ETag; order cleanup runs before customer cleanup. Cleanup failures fail the test and appear in the report. No broad deletes. If the API rejects a released order or blocked customer, manually reopen/unblock and remove only the identified test records in the sandbox. API filter support and UI selectors must be validated against the actual tenant. A hard process termination can leave records behind. No automatic retries of destructive requests.

## Evidence and CI
Evidence is stored at the project root in `Test_Results/Videos`, `Test_Results/Screenshots`, and `Test_Results/Reports`. Names include the test, local timestamp and a unique suffix; videos and HTML reports also include the outcome. HTML reports link to screenshots and videos. Raw recordings are temporarily stored in `Videos/_pending` and may remain after an interrupted run. For aggregated results use `dotnet test --results-directory Test_Results/Reports --logger trx`. CI builds and runs offline unit tests only; live tests require secrets and a separately authorized environment. Tests are intentionally sequential. No automatic publication of potentially sensitive evidence.

## Validation status
Source revision only: .NET SDK and live Business Central were unavailable in the editing environment. Compilation, selectors, API behavior, logout and deletion of released orders remain to be verified. Existing UI locators were retained where possible. No license is specified.

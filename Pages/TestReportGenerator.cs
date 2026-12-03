using System;
using System.IO;
using System.Text;

namespace ERA.D365.Tests.Playwright.Pages
{
    public class TestReportGenerator
    {
        private readonly string _screenshotsFolder;
        private readonly string _reportFolder;

        public TestReportGenerator(string screenshotsFolder)
        {
            _screenshotsFolder = screenshotsFolder;
            _reportFolder = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\..\reports\"));
            
            if (!Directory.Exists(_reportFolder))
            {
                Directory.CreateDirectory(_reportFolder);
            }
        }

        public void GenerateReport(string testName, bool isPassed, string duration, string? errorMessage = null)
        {
            string reportPath = Path.Combine(_reportFolder, "test-report.html");
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            
            string status = isPassed ? "PASSED" : "FAILED";
            string statusColor = isPassed ? "#28a745" : "#dc3545";
            
            string errorSection = "";
            if (!isPassed && !string.IsNullOrEmpty(errorMessage))
            {
                errorSection = $@"
                <div class='error-section'>
                    <h3>Error Details</h3>
                    <pre>{System.Security.SecurityElement.Escape(errorMessage)}</pre>
                </div>";
            }

            // Calculer le chemin relatif vers les screenshots
            string relativeScreenshotsPath = Path.GetRelativePath(_reportFolder, _screenshotsFolder);

            string html = $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>D365 Test Report - {timestamp}</title>
    <style>
        * {{ margin: 0; padding: 0; box-sizing: border-box; }}
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background: #f5f5f5; padding: 20px; }}
        .container {{ max-width: 1200px; margin: 0 auto; background: white; padding: 30px; border-radius: 10px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }}
        h1 {{ color: #0078d4; margin-bottom: 10px; }}
        .timestamp {{ color: #666; margin-bottom: 30px; }}
        .summary {{ display: grid; grid-template-columns: repeat(auto-fit, minmax(200px, 1fr)); gap: 20px; margin-bottom: 30px; }}
        .summary-card {{ background: #f8f9fa; padding: 20px; border-radius: 8px; border-left: 4px solid #0078d4; }}
        .summary-card h3 {{ color: #666; font-size: 14px; margin-bottom: 10px; }}
        .summary-card .value {{ font-size: 24px; font-weight: bold; color: #333; }}
        .test-result {{ background: #f8f9fa; padding: 20px; border-radius: 8px; margin-bottom: 20px; }}
        .test-result h2 {{ margin-bottom: 15px; }}
        .status {{ display: inline-block; padding: 5px 15px; border-radius: 20px; color: white; font-weight: bold; background: {statusColor}; }}
        .screenshots {{ margin-top: 20px; }}
        .screenshots img {{ max-width: 100%; border: 1px solid #ddd; border-radius: 5px; margin: 10px 0; }}
        .error-section {{ background: #fff3cd; border: 1px solid #ffc107; padding: 15px; border-radius: 5px; margin-top: 20px; }}
        .error-section pre {{ background: #f8f9fa; padding: 10px; overflow-x: auto; }}
        .footer {{ text-align: center; color: #666; margin-top: 30px; padding-top: 20px; border-top: 1px solid #ddd; }}
    </style>
</head>
<body>
    <div class='container'>
        <h1>D365 Business Central - Test Report</h1>
        <p class='timestamp'>Generated: {timestamp}</p>
        
        <div class='summary'>
            <div class='summary-card'>
                <h3>Total Tests</h3>
                <div class='value'>1</div>
            </div>
            <div class='summary-card'>
                <h3>Passed</h3>
                <div class='value'>{(isPassed ? "1" : "0")}</div>
            </div>
            <div class='summary-card'>
                <h3>Failed</h3>
                <div class='value'>{(isPassed ? "0" : "1")}</div>
            </div>
            <div class='summary-card'>
                <h3>Duration</h3>
                <div class='value'>{duration}</div>
            </div>
        </div>

        <div class='test-result'>
            <h2>{testName} <span class='status'>{status}</span></h2>
            {errorSection}
            
            <div class='screenshots'>
                <h3>Test Evidence</h3>";

            // Lister les screenshots SANS les copier
            if (Directory.Exists(_screenshotsFolder))
            {
                foreach (string file in Directory.GetFiles(_screenshotsFolder, "*.png"))
                {
                    string fileName = Path.GetFileName(file);
                    html += $@"
                <div>
                    <h4>{fileName}</h4>
                    <img src='{relativeScreenshotsPath}/{fileName}' alt='{fileName}'>
                </div>";
                }
            }

            html += $@"
            </div>
        </div>

        <div class='footer'>
            <p>Generated by Playwright + C# Automation Framework</p>
            <p>ERA D365 Tests - Hocine Benbara</p>
        </div>
    </div>
</body>
</html>";

            File.WriteAllText(reportPath, html);
            Console.WriteLine($"Test report generated: {reportPath}");
        }
    }
}
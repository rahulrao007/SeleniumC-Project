using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using OpenQA.Selenium;

namespace AmazonSeleniumFramework.Reports;

public static class ExtentReportManager
{
    private static ExtentReports? _extent;
    private static ExtentSparkReporter? _sparkReporter;
    private static readonly ThreadLocal<ExtentTest> CurrentTest = new();

    private static readonly string ProjectRoot = GetProjectRoot();
    private static readonly string ReportDirectory = Path.Combine(ProjectRoot, "Reports");
    private static readonly string ScreenshotDirectory = Path.Combine(ReportDirectory, "Screenshots");
    private const string ReportFileName = "extent-report.html";

    public static string ReportPath => Path.Combine(ReportDirectory, ReportFileName);

    private static string GetProjectRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null &&
               !File.Exists(Path.Combine(directory.FullName, "AmazonSeleniumFramework.csproj")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? Directory.GetCurrentDirectory();
    }

    public static void InitReport()
    {
        Directory.CreateDirectory(ReportDirectory);
        Directory.CreateDirectory(ScreenshotDirectory);
        ClearPreviousRunArtifacts();

        _sparkReporter = new ExtentSparkReporter(ReportPath);
        _sparkReporter.Config.ReportName = "Amazon Selenium Automation Report";
        _sparkReporter.Config.DocumentTitle = "Automation Test Report";
        _sparkReporter.Config.Theme = AventStack.ExtentReports.Reporter.Config.Theme.Standard;

        _extent = new ExtentReports();
        _extent.AttachReporter(_sparkReporter);
        _extent.AddSystemInfo("OS", Environment.OSVersion.ToString());
        _extent.AddSystemInfo("Browser", "Chrome");
        _extent.AddSystemInfo("Framework", "NUnit + Selenium C#");
    }

    public static void CreateTest(string testName, string? description = null)
    {
        if (_extent == null)
            InitReport();

        var test = _extent!.CreateTest(testName, description);
        CurrentTest.Value = test;
    }

    public static void LogInfo(string message)
    {
        CurrentTest.Value?.Info(message);
    }

    public static void LogPass(string message)
    {
        CurrentTest.Value?.Pass(message);
    }

    public static void LogFail(string message)
    {
        CurrentTest.Value?.Fail(message);
    }

    public static void AddScreenshot(IWebDriver driver, string screenshotName)
    {
        if (driver is not ITakesScreenshot takesScreenshot)
            return;

        var screenshot = takesScreenshot.GetScreenshot();
        var fileName = $"{screenshotName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
        var filePath = Path.Combine(ScreenshotDirectory, fileName);
        screenshot.SaveAsFile(filePath);

        // Embed as base64 so the image always renders in the HTML report
        CurrentTest.Value?.AddScreenCaptureFromBase64String(
            screenshot.AsBase64EncodedString,
            fileName);
    }

    private static void ClearPreviousRunArtifacts()
    {
        if (Directory.Exists(ScreenshotDirectory))
        {
            foreach (var file in Directory.GetFiles(ScreenshotDirectory))
                File.Delete(file);
        }

        if (File.Exists(ReportPath))
            File.Delete(ReportPath);
    }

    public static void FlushReport()
    {
        _extent?.Flush();
    }
}

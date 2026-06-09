using AmazonSeleniumFramework.Reports;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace AmazonSeleniumFramework.Base;

public abstract class BaseTest
{
    protected IWebDriver Driver { get; private set; } = null!;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        ExtentReportManager.InitReport();
    }

    [SetUp]
    public void SetUp()
    {
        var testName = TestContext.CurrentContext.Test.Name;
        ExtentReportManager.CreateTest(testName);

        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");
        options.AddArgument("--disable-notifications");

        Driver = new ChromeDriver(options);
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

        ExtentReportManager.LogInfo($"Browser launched for test: {testName}");
    }

    [TearDown]
    public void TearDown()
    {
        var testContext = TestContext.CurrentContext;
        var testName = testContext.Test.Name;
        var status = testContext.Result.Outcome.Status;

        if (status == TestStatus.Failed)
        {
            ExtentReportManager.AddScreenshot(Driver, testName);
            ExtentReportManager.LogFail($"Test failed: {testContext.Result.Message}");
        }
        else
        {
            ExtentReportManager.LogPass("Test completed successfully");
        }

        Driver?.Quit();
        Driver?.Dispose();

        ExtentReportManager.FlushReport();

        TestContext.WriteLine($"HTML Report: {Path.GetFullPath(ExtentReportManager.ReportPath)}");
    }
}

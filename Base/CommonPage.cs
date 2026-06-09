using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using AmazonSeleniumFramework.Reports;

namespace AmazonSeleniumFramework.Base;

public class CommonPage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    public CommonPage(IWebDriver driver)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(15));
    }

    protected void NavigateToUrl(string url)
    {
        Driver.Navigate().GoToUrl(url);
    }

    protected void Click(string xpath)
    {
        var element = Wait.Until(d => d.FindElement(By.XPath(xpath)));
        element.Click();
    }

    protected void ClearAndSendKeys(string xpath, string text)
    {
        var element = Wait.Until(d => d.FindElement(By.XPath(xpath)));
        element.Clear();
        element.SendKeys(text);
    }

    protected string GetText(string xpath)
    {
        var element = Wait.Until(d => d.FindElement(By.XPath(xpath)));
        return element.Text;
    }

    protected void LogStep(string message)
    {
        ExtentReportManager.LogInfo(message);
        TestContext.WriteLine(message);
    }

    protected void AssertTextContains(string xpath, string expectedText)
    {
        var actualText = GetText(xpath);
        Assert.That(actualText, Does.Contain(expectedText),
            $"Expected text '{expectedText}' was not found. Actual text: '{actualText}'");
    }
}

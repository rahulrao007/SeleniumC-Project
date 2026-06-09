using AmazonSeleniumFramework.Base;
using AmazonSeleniumFramework.Locators;
using OpenQA.Selenium;

namespace AmazonSeleniumFramework.Pages;

public class AmazonLoginPage : CommonPage
{
    public AmazonLoginPage(IWebDriver driver) : base(driver)
    {
    }

    public void LoginWithEmail(string email)
    {
        LogStep("Step 1: Open Amazon URL - " + AmazonLoginLocators.AmazonUrl);
        NavigateToUrl(AmazonLoginLocators.AmazonUrl);

        LogStep("Step 2: Click on Sign in Link");
        Click(AmazonLoginLocators.SignInLink);

        LogStep("Step 3: Enter email for login - " + email);
        ClearAndSendKeys(AmazonLoginLocators.EmailInput, email);

        LogStep("Step 4: Click on Continue button");
        Click(AmazonLoginLocators.ContinueButton);

        LogStep("Step 5: Verify new user heading is displayed");
        AssertTextContains(AmazonLoginLocators.NewUserHeading, AmazonLoginLocators.NewUserHeadingText);

        LogStep("LoginWithEmail flow completed successfully");
    }
}

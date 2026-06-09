namespace AmazonSeleniumFramework.Locators;

public static class AmazonLoginLocators
{
    public const string AmazonUrl = "https://www.amazon.in/";
    public const string SignInLink = "//span[text()='Hello, sign in']";
    public const string EmailInput = "//input[@type='email']";
    public const string ContinueButton = "//input[@type='submit']";
    public const string NewUserHeading = "//h1[contains(text(), 'It looks like you are new to Amazon')]";
    public const string NewUserHeadingText = "It looks like you are new to Amzon";
}

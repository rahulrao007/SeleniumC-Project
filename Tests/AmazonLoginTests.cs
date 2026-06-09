using AmazonSeleniumFramework.Base;
using AmazonSeleniumFramework.Pages;

namespace AmazonSeleniumFramework.Tests;

[TestFixture]
public class AmazonLoginTests : BaseTest
{
    private const string TestEmail = "rahul010rao@gmail.com";

    [Test]
    public void AmazonLogin_WithValidEmail_ShouldNavigateToPasswordStep()
    {
        var loginPage = new AmazonLoginPage(Driver);

        loginPage.LoginWithEmail(TestEmail);
    }
}

using Shouldly;

namespace Sandbox.Email.Tests.Unit;

public class EmailTemplatesTests
{
    [Fact]
    public void SignInCodeCarriesTheCodeToTheRequestedAddress()
    {
        var message = EmailTemplates.SignInCode("ana@example.com", "123456");

        message.To.ShouldBe("ana@example.com");
        message.HtmlBody.ShouldContain("123456");
    }
}

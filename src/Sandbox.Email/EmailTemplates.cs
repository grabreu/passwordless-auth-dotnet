namespace Sandbox.Email;

public static class EmailTemplates
{
    public static EmailMessage SignInCode(string to, string code) => new(
        to,
        "Your sign-in code",
        $"<p>Your sign-in code is <strong>{code}</strong>.</p>");
}

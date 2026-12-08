namespace Movies.API.Request.Login;

public class AuthRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string RecaptchaToken { get; set; } = string.Empty;
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movies.API.Authentication;
using Movies.API.DatabaseContext;
using Movies.API.Encrypt;
using Movies.API.Request.Login;

namespace Movies.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Login([FromBody] AuthRequest request)
    {
        // Valida reCAPTCHA antes de autenticar
        var (isHuman, reason) = await Services.RecaptchaService.ValidateToken(request.RecaptchaToken, "login");
        if (!isHuman)
            return BadRequest($"reCAPTCHA failed: {reason}");

        using var connection = new DataContext();

        var user = connection.Users.AsNoTracking().FirstOrDefault(x => x.Username == request.Username && x.Password == PasswordEncryptor.EncryptPassword(request.Password));

        if (user is null)
            return BadRequest("Login failed!");

        var token = JwtAuthManager.GenerateToken(user.Username);

        return Ok($"Login successfull! Jwt: {token}");
    }
}

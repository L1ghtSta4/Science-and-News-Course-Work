using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Science_and_News.Models.Auth;

namespace Science_and_News.Controllers;

public class AuthController : Controller
{
    private static readonly List<UserCredential> UserCredentials = [
        new()
        {
            Username = "user",
            Password = "user"
        }
    ];

    [HttpGet, Route("login")]
    public IActionResult LoginView()
    {
        return View("Login");
    }

    [HttpGet, Route("register")]
    public IActionResult RegisterView()
    {
        return View("Register");
    }

    [HttpPost, Route("login")]
    public async Task<IActionResult> Login([FromForm] string username, [FromForm] string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return View("Login", new LoginModel()
            {
                ErrorMessage = "Empty username or password"
            });
        }

        var credential = UserCredentials.SingleOrDefault(p=>p.Username == username && p.Password == password);
        if (credential is null) return View("Login", new LoginModel()
        {
            ErrorMessage = "Invalid credentials"
        });

        var claims = new Claim[]
        {
            new(ClaimTypes.Name, username)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return Redirect("/news");
    }

    [HttpPost, Route("register")]
    public async Task<IActionResult> Register([FromForm] string username, [FromForm] string password)
    {
        if(string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            return View("Register", new RegisterModel
            {
                ErrorMessage = "Username or password is empty"
            });
        }

        if (UserCredentials.FirstOrDefault(p => p.Username == username) is not null)
        {
            return View("Register", new RegisterModel
            {
                ErrorMessage = "Username is taken"
            });
        }

        UserCredentials.Add(new UserCredential()
        {
            Username = username,
            Password = password
        });

        return await Login(username, password);
    }

    [HttpGet, Route("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Redirect("/");
    }
}

internal class UserCredential
{
    public required string Username { get; set; }
    public required string Password { get; set; }
}
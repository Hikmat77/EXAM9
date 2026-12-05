using System.Net;
using Application.DTOs.auth;
using Application.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Services;

namespace WebAPI.Controllers;

[ApiController]
[Route("auth")]
public sealed class AuthController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    TokenService tokenService,
    IEmailSender emailSender,
    IConfiguration configuration) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var user = new AppUser
        {
            UserName = request.Username.Trim(),
            Email = request.Email.Trim(),
            FullName = request.FullName
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code is "DuplicateUserName" or "DuplicateEmail"))
                return Conflict(new { message = "User already exists." });

            return BadRequest(result.Errors);
        }

        await userManager.AddToRoleAsync(user, "User");

        return StatusCode(StatusCodes.Status201Created, new
        {
            message = "Registered successfully.",
            role = "User"
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        var user = await userManager.FindByNameAsync(request.Username.Trim());
        if (user is null)
            return Unauthorized(new { message = "Wrong username or password." });

        var result = await signInManager.CheckPasswordSignInAsync(
            user, request.Password, lockoutOnFailure: true);

        if (result.IsLockedOut)
            return StatusCode(423, new { message = "Account is locked. Try again later." });

        if (!result.Succeeded)
            return Unauthorized(new { message = "Wrong username or password." });

        var roles = await userManager.GetRolesAsync(user);
        var token = tokenService.CreateToken(user, roles);

        return Ok(new AuthResponse(token, roles.FirstOrDefault() ?? "User"));
    }

    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout() =>
        Ok(new { message = "Logged out. Delete the token on the client." });

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)
    {
        const string sameResponse = "If that email exists, a reset link has been sent.";

        var user = await userManager.FindByEmailAsync(request.Email.Trim());

        if (user is null)
            return Ok(new { message = sameResponse });

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var encoded = WebUtility.UrlEncode(token);
        var frontendBaseUrl = configuration["Frontend:BaseUrl"];
        var resetLink = $"{frontendBaseUrl}/reset-password?userId={user.Id}&token={encoded}";

        await emailSender.SendEmailAsync(user.Email!, "Reset your password",
            $"Click here to reset your password: <a href=\"{resetLink}\">{resetLink}</a>");

        return Ok(new { message = sameResponse });
    }


    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        var user = await userManager.FindByIdAsync(request.UserId);
        if (user is null)
            return BadRequest(new { message = "Invalid request." });

        var result = await userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok(new { message = "Password has been reset successfully." });
    }
}

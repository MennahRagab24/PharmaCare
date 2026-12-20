using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PharmaCare.Data;
using PharmaCare.DTOs;
using PharmaCare.Entities;
using PharmaCare.Services;

namespace PharmaCare.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    private const string AccessCookie = "access_token";
    private const string RefreshCookie = "refresh_token";
    private const string RememberCookie = "remember_me";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly AppDbContext _context;
    private readonly TokenService _tokenService;
    private readonly IEmailSender _emailSender;
    private readonly JwtSettings _jwt;
    private readonly IConfiguration _configuration;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        AppDbContext context,
        TokenService tokenService,
        IEmailSender emailSender,
        IOptions<JwtSettings> jwt,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _context = context;
        _tokenService = tokenService;
        _emailSender = emailSender;
        _jwt = jwt.Value;
        _configuration = configuration;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var role = request.Role.Trim().ToLowerInvariant();
        if (role == "admin")
            return BadRequest("Role is not allowed for registration.");

        if (!AllowedValues.UserRoles.Contains(role))
            return BadRequest("Role is not valid.");

        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser is not null)
            return Conflict("Email is already registered.");

        var phoneTaken = await _userManager.Users.AnyAsync(u => u.PhoneNumber == request.Phone);
        if (phoneTaken)
            return Conflict("Phone is already registered.");

        var user = new ApplicationUser
        {
            FullName = request.FullName,
            UserName = request.Email,
            Email = request.Email,
            PhoneNumber = request.Phone,
            Role = role,
            AuthProvider = "local",
            Status = "active",
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        return CreatedAtAction(nameof(Me), new AuthResponse(
            user.Id,
            user.FullName,
            user.Email!,
            user.PhoneNumber!,
            user.Role,
            user.Status));
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<SessionResponse>> Login(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null || user.AuthProvider != "local")
            return Unauthorized("Invalid credentials.");

        if (user.Status != "active")
            return Unauthorized("Account is not active.");

        var check = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (!check.Succeeded)
            return Unauthorized("Invalid credentials.");

        await IssueSession(user, request.RememberMe);

        return Ok(new SessionResponse(_jwt.AccessMinutes * 60, ToResponse(user)));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<ActionResult<SessionResponse>> Refresh()
    {
        var raw = Request.Cookies[RefreshCookie];
        if (string.IsNullOrEmpty(raw))
            return Unauthorized();

        var hash = TokenService.Hash(raw);
        var stored = await _context.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash);

        if (stored is null || stored.RevokedAt is not null || stored.ExpiresAt <= DateTime.UtcNow)
            return Unauthorized();

        if (stored.User.Status != "active")
            return Unauthorized();

        stored.RevokedAt = DateTime.UtcNow;
        var remember = Request.Cookies[RememberCookie] == "1";
        await _context.SaveChangesAsync();

        await IssueSession(stored.User, remember);

        return Ok(new SessionResponse(_jwt.AccessMinutes * 60, ToResponse(stored.User)));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var raw = Request.Cookies[RefreshCookie];
        if (!string.IsNullOrEmpty(raw))
        {
            var hash = TokenService.Hash(raw);
            var stored = await _context.RefreshTokens
                .FirstOrDefaultAsync(t => t.TokenHash == hash && t.RevokedAt == null);

            if (stored is not null)
            {
                stored.RevokedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        ClearCookies();
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<AuthResponse>> Me()
    {
        var userId = User.GetUserId();
        var user = await _userManager.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user is null)
            return Unauthorized();

        return Ok(ToResponse(user));
    }

    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is not null && user.AuthProvider == "local" && user.Status == "active")
        {
            var raw = _tokenService.CreateRandomToken();
            _context.PasswordResetTokens.Add(new PasswordResetToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                TokenHash = TokenService.Hash(raw),
                ExpiresAt = DateTime.UtcNow.AddMinutes(30),
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();

            var baseUrl = _configuration["Frontend:BaseUrl"] ?? "http://localhost:3000";
            var link = $"{baseUrl}/reset-password?token={raw}";
            await _emailSender.SendAsync(
                user.Email!,
                "PharmaCare password reset",
                $"Use this link to reset your password. It is valid for 30 minutes: {link}");
        }

        return Accepted();
    }

    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest request)
    {
        var hash = TokenService.Hash(request.Token);
        var token = await _context.PasswordResetTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash);

        if (token is null || token.UsedAt is not null || token.ExpiresAt <= DateTime.UtcNow)
            return BadRequest("Reset link is invalid or expired.");

        var identityToken = await _userManager.GeneratePasswordResetTokenAsync(token.User);
        var result = await _userManager.ResetPasswordAsync(token.User, identityToken, request.NewPassword);
        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        token.UsedAt = DateTime.UtcNow;

        var activeTokens = await _context.RefreshTokens
            .Where(t => t.UserId == token.UserId && t.RevokedAt == null)
            .ToListAsync();
        foreach (var refreshToken in activeTokens)
            refreshToken.RevokedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    private async Task IssueSession(ApplicationUser user, bool rememberMe)
    {
        var (accessToken, accessExpires) = _tokenService.CreateAccessToken(user);
        var rawRefresh = _tokenService.CreateRandomToken();
        var refreshDays = rememberMe ? _jwt.RememberMeDays : _jwt.RefreshDays;
        var refreshExpires = DateTime.UtcNow.AddDays(refreshDays);

        _context.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = TokenService.Hash(rawRefresh),
            ExpiresAt = refreshExpires,
            BrowserInfo = Request.Headers.UserAgent.ToString() is { Length: > 0 } ua ? ua[..Math.Min(ua.Length, 255)] : null
        });
        await _context.SaveChangesAsync();

        Response.Cookies.Append(AccessCookie, accessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = new DateTimeOffset(accessExpires, TimeSpan.Zero)
        });

        var refreshOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Lax,
            Path = "/api/v1/auth"
        };
        if (rememberMe)
            refreshOptions.Expires = new DateTimeOffset(refreshExpires, TimeSpan.Zero);

        Response.Cookies.Append(RefreshCookie, rawRefresh, refreshOptions);
        Response.Cookies.Append(RememberCookie, rememberMe ? "1" : "0", refreshOptions);
    }

    private void ClearCookies()
    {
        Response.Cookies.Delete(AccessCookie, new CookieOptions { Path = "/", Secure = true, SameSite = SameSiteMode.Lax });
        Response.Cookies.Delete(RefreshCookie, new CookieOptions { Path = "/api/v1/auth", Secure = true, SameSite = SameSiteMode.Lax });
        Response.Cookies.Delete(RememberCookie, new CookieOptions { Path = "/api/v1/auth", Secure = true, SameSite = SameSiteMode.Lax });
    }

    private static AuthResponse ToResponse(ApplicationUser user)
    {
        return new AuthResponse(
            user.Id,
            user.FullName,
            user.Email!,
            user.PhoneNumber!,
            user.Role,
            user.Status);
    }
}

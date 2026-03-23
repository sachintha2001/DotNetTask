using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DotNetTask.Server.Data;
using DotNetTask.Server.Models;

namespace DotNetTask.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;

        private const string SessionCookie = "session_id";

        public AuthController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == loginDto.Username && u.Password == loginDto.Password);
            if (user == null) return Unauthorized("Invalid Credentials");

            var accessToken = GenerateAccessToken(user.Username);
            var refreshToken = GenerateRefreshToken();
            var now = DateTime.UtcNow;
            var sessionId = GenerateSessionId();
            var sessionHash = ComputeSha256(sessionId);

            var userSession = new UserSession
            {
                UserId = user.Id,
                SessionIdHash = sessionHash,
                AccessTokenJwt = accessToken,
                AccessTokenExpiryTime = now.AddMinutes(15),
                RefreshToken = refreshToken,
                RefreshTokenExpiryTime = now.AddDays(7),
                IsRevoked = false,
                CreatedAtUtc = now,
                UpdatedAtUtc = now
            };

            _context.UserSessions.Add(userSession);
            _context.SaveChanges();

            AppendSessionCookie(sessionId);

            return Ok(new { Username = user.Username });
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult Me()
        {
            var name = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(name)) return Unauthorized();
            return Ok(new { Username = name });
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        public IActionResult Refresh()
        {
            var session = GetSessionFromCookie();
            if (session == null || session.IsRevoked) return Unauthorized();

            if (session.RefreshTokenExpiryTime < DateTime.UtcNow)
                return Unauthorized();

            var user = _context.Users.FirstOrDefault(u => u.Id == session.UserId);
            if (user == null) return Unauthorized();

            var newAccess = GenerateAccessToken(user.Username);
            var newRefresh = GenerateRefreshToken();
            var now = DateTime.UtcNow;

            session.AccessTokenJwt = newAccess;
            session.AccessTokenExpiryTime = now.AddMinutes(15);
            session.RefreshToken = newRefresh;
            session.RefreshTokenExpiryTime = now.AddDays(7);
            session.UpdatedAtUtc = now;
            _context.SaveChanges();

            return Ok();
        }

        [HttpPost("logout")]
        [AllowAnonymous]
        public IActionResult Logout()
        {
            var session = GetSessionFromCookie();
            if (session != null)
            {
                session.IsRevoked = true;
                session.UpdatedAtUtc = DateTime.UtcNow;
                _context.SaveChanges();
            }

            ClearSessionCookie();
            return Ok();
        }

        private UserSession? GetSessionFromCookie()
        {
            var sessionId = Request.Cookies[SessionCookie];
            if (string.IsNullOrWhiteSpace(sessionId)) return null;

            var hash = ComputeSha256(sessionId);
            return _context.UserSessions.FirstOrDefault(s => s.SessionIdHash == hash);
        }

        private void AppendSessionCookie(string sessionId)
        {
            var options = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/",
                MaxAge = TimeSpan.FromDays(7)
            };
            Response.Cookies.Append(SessionCookie, sessionId, options);
        }

        private void ClearSessionCookie()
        {
            Response.Cookies.Delete(SessionCookie, new CookieOptions { Path = "/", Secure = true, SameSite = SameSiteMode.Lax });
        }

        private string GenerateAccessToken(string username)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new[] { new Claim(ClaimTypes.Name, username) };
            var token = new JwtSecurityToken(
                _configuration["Jwt:Issuer"],
                _configuration["Jwt:Audience"],
                claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: credentials);
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private static string GenerateSessionId()
        {
            var bytes = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return Convert.ToBase64String(bytes);
        }

        private static string ComputeSha256(string value)
        {
            var bytes = Encoding.UTF8.GetBytes(value);
            var hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash);
        }
    }

    public class LoginDto
    {
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
    }
}

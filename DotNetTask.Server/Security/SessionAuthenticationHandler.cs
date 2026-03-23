using DotNetTask.Server.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;

namespace DotNetTask.Server.Security
{
    public class SessionAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SchemeName = "SessionScheme";

        private readonly AppDbContext _dbContext;
        private readonly IConfiguration _configuration;

        public SessionAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            AppDbContext dbContext,
            IConfiguration configuration)
            : base(options, logger, encoder)
        {
            _dbContext = dbContext;
            _configuration = configuration;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var sessionId = Request.Cookies["session_id"];
            if (string.IsNullOrWhiteSpace(sessionId))
            {
                return AuthenticateResult.NoResult();
            }

            var sessionHash = ComputeSha256(sessionId);
            var session = await _dbContext.UserSessions
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SessionIdHash == sessionHash);

            if (session == null || session.IsRevoked || session.AccessTokenExpiryTime < DateTime.UtcNow)
            {
                return AuthenticateResult.Fail("Invalid session.");
            }

            var validation = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidAudience = _configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!)),
                ClockSkew = TimeSpan.FromSeconds(15)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                var principal = tokenHandler.ValidateToken(session.AccessTokenJwt, validation, out _);
                var ticket = new AuthenticationTicket(principal, SchemeName);
                return AuthenticateResult.Success(ticket);
            }
            catch
            {
                return AuthenticateResult.Fail("Access token validation failed.");
            }
        }

        private static string ComputeSha256(string value)
        {
            var bytes = Encoding.UTF8.GetBytes(value);
            var hash = SHA256.HashData(bytes);
            return Convert.ToHexString(hash);
        }
    }
}

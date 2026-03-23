namespace DotNetTask.Server.Models
{
    public class UserSession
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string SessionIdHash { get; set; } = "";
        public string AccessTokenJwt { get; set; } = "";
        public DateTime AccessTokenExpiryTime { get; set; }
        public string RefreshToken { get; set; } = "";
        public DateTime RefreshTokenExpiryTime { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime UpdatedAtUtc { get; set; }
    }
}

namespace MovieCore.DTOs
{
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        public IList<string> Roles { get; set; }
            = new List<string>();
    }
}

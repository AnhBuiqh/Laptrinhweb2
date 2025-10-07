namespace Laptrinhweb2.Models.DTO
{
    public class LoginRequestDTO
    {
        public string JwtToken { get; set; }
        public string Username { get; internal set; }
        public string Password { get; internal set; }
    }
}

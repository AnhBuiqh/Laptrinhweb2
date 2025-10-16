using System.ComponentModel.DataAnnotations;

namespace Laptrinhweb2.Models.DTO
{
    public class LoginRequestDTO
    {
        [Required]
        [DataType(DataType.Text)]
        public string Username { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}

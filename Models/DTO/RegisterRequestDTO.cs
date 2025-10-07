using System.ComponentModel.DataAnnotations;

namespace Laptrinhweb2.Models.DTO
{
    public class RegisterRequestDTO
    {
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public string[] Roles { get; set; }
        public string Username { get; internal set; }
    }
}

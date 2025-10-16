using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Laptrinhweb2.Models.DTO
{
    public class ImageUploadRequestDTO
    {
        [Required(ErrorMessage ="File is required")]
        public IFormFile File { get; set; }
        [Required(ErrorMessage ="File name is required")]
        public string FileName { get; set; }
        public string? FileDescription { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Laptrinhweb2.Models.DTO
{
    public class AddBookRequestDTO
    {
        [Required]
        [MinLength(10)]
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool IsRead { get; set; }
        [Range(0, 5, ErrorMessage = "From 0 to 5")]
        public double Rate { get; set; }
        public string CoverUrl { get; set; }
        public int PublisherId { get; set; }
        public List<int> AuthorId { get; set; }
        public string Genre { get; set; }
        public DateTime? DateRead { get; set; } 
        public DateTime DateAdded { get; set; } 
    }
}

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
        public double Rate { get; set; }
        public string CoverUrl { get; set; }
        public int PublisherId { get; set; }
        public object PublisherID { get; internal set; }
        public List<int> AuthorIds { get; set; }
        public string Genre { get; internal set; }
        public DateTime? DateRead { get; internal set; }
        [Range(0,5, ErrorMessage = "From 0 to 5")]
        public DateTime DateAdded { get; internal set; }
    }
}

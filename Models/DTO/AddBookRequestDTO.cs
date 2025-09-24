
namespace Laptrinhweb2.Models.DTO
{
    public class AddBookRequestDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsRead { get; set; }
        public double Rate { get; set; }
        public string CoverUrl { get; set; }
        public int PublisherId { get; set; }
        public object PublisherID { get; internal set; }
        public List<int> AuthorIds { get; set; }
        public string Genre { get; internal set; }
        public DateTime? DateRead { get; internal set; }
        public DateTime DateAdded { get; internal set; }
    }
}

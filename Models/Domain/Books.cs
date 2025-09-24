using System.ComponentModel.DataAnnotations;

namespace Laptrinhweb2.Models.Domain
{
    public class Books
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsRead { get; set; }
        public DateTime? DateRead { get; set; }
        public int? Rate { get; set; }
        public string Genre { get; set; }
        public string? CoverUrl { get; set; }
        public DateTime DateAdded { get; set; }
        //navigation property - one publisher has many books
        public int PublisherId { get; set; }
        public object PublisherID { get; internal set; }
        public Publishers Publisher { get; set; }
        //navigational property - many authors have many books
        public List<Book_Authors> Book_Authors { get; set; }


    }
}

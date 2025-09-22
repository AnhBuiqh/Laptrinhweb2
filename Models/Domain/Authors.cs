using System.ComponentModel.DataAnnotations;

namespace Laptrinhweb2.Models.Domain
{
    public class Authors
    {
        [Key]
        public int Id { get; set; }
        public string FullName { get; set; }
        //navigational property - many authors have many books
        public List<Book_Authors> Book_Authors { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace Laptrinhweb2.Models.Domain
{
    public class Publishers
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        //navigation property - one publisher has many books
        public List<Books> Books { get; set; }
    }
}

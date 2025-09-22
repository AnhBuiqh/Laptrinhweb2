namespace Laptrinhweb2.Models.Domain
{
    public class Book_Authors
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        //navigation property - one book has many authors
        public Books Book { get; set; }
        public int AuthorId { get; set; }
        //navigation property - one author has many book_authors
        public Authors Author { get; set; }
    }
}

using Laptrinhweb2.Data;
using Laptrinhweb2.Models.DTO;
using Microsoft.AspNetCore.Http;
using Laptrinhweb2.Models.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace Laptrinhweb2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        public BookController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        //GET https://localhost:port/api/book/get-all-books
        [HttpGet("get-all-books")]
        public ActionResult GetAllBooks()
        {
            var allBooksDomain = _dbContext.Books.ToList();
            var allBooksDTO = allBooksDomain.Select(book => new BookDTO()
            {
                Id = book.Id,
                Title = book.Title,
                Description = book.Description,
                IsRead = book.IsRead,
                DateRead = book.DateRead,
                Rate = book.Rate,
                Genre = book.Genre,
                CoverUrl = book.CoverUrl,
                DateAdded = book.DateAdded,
                PublisherName = book.Publisher?.Name,
                AuthorNames = book.Book_Authors?.Select(ba => ba.Author.FullName).ToList()
            }).ToList();
            return Ok(allBooksDTO);
        }

        //GET: api/books/get-book-by-id/{id}
        [HttpGet("get-book-by-id/{id}")]
        public ActionResult GetBookById([FromRoute]int id)
        {
            //get book Domain model from Db
            var bookDomain = _dbContext.Books.FirstOrDefault(n => n.Id == id);
            if (bookDomain == null)
            {
                return NotFound();
            }
            //Map Domain Model to DTO
            var bookDTO = new BookDTO
            {
                Id = bookDomain.Id,
                Title = bookDomain.Title,
                Description = bookDomain.Description,
                IsRead = bookDomain.IsRead,
                DateRead = bookDomain.DateRead,
                Rate = bookDomain.Rate,
                Genre = bookDomain.Genre,
                CoverUrl = bookDomain.CoverUrl,
                DateAdded = bookDomain.DateAdded,
                PublisherName = bookDomain.Publisher?.Name,
                AuthorNames = bookDomain.Book_Authors?.Select(ba => ba.Author.FullName).ToList()
            };
            return Ok(bookDTO);
        }
        //POST: api/books/add-book
        [HttpPost("add-book")]
        public ActionResult AddBook([FromBody] AddBookRequestDTO addBookRequestDTO)
        {
            var bookDomainModel = new Books
            {
                Title = addBookRequestDTO.Title,
                Description = addBookRequestDTO.Description,
                IsRead = addBookRequestDTO.IsRead,
                DateRead = addBookRequestDTO.DateRead,
                Rate = (int?)addBookRequestDTO.Rate,
                Genre = addBookRequestDTO.Genre,
                CoverUrl = addBookRequestDTO.CoverUrl,
                DateAdded = DateTime.Now,
                PublisherId = addBookRequestDTO.PublisherId
            };
            _dbContext.Books.Add(bookDomainModel);
            _dbContext.SaveChanges();

            foreach (var authorId in addBookRequestDTO.AuthorIds)
            {
                var bookAuthor = new Book_Authors
                {
                    AuthorId = authorId,
                    Book = bookDomainModel
                };
                _dbContext.Book_Authors.Add(bookAuthor);
                _dbContext.SaveChanges();
            }
            return Ok();
        }
        //PUT: api/books/update-book-by-id/{id}
        [HttpPut("update-book-by-id/{id}")]
        public ActionResult UpdateBookById(int id, [FromBody] AddBookRequestDTO bookDTO)
        {
            var bookDomain = _dbContext.Books.FirstOrDefault(n => n.Id == id);
            if (bookDomain != null)
            {
                _dbContext.Book_Authors.Where(a => a.BookId == id).ToList();
                _dbContext.SaveChanges();
            }
            foreach (var authorId in bookDTO.AuthorIds)
            {
                var bookAuthor = new Book_Authors
                {
                    AuthorId = authorId,
                    BookId = id
                };
                _dbContext.Book_Authors.Add(bookAuthor);
                _dbContext.SaveChanges();
            }
            return Ok(bookDTO);
        }
        //DELETE: api/books/delete-book-by-id/{id}
        [HttpDelete("delete-book-by-id/{id}")]
        public IActionResult DeleteBookById(int id)
        { 
            var bookDomain = _dbContext.Books.FirstOrDefault(n => n.Id == id);
            if (bookDomain != null)
            {
                return NotFound();
            }
            _dbContext.Books.Remove(bookDomain);
            _dbContext.SaveChanges();
            return Ok();
        }
    }
}

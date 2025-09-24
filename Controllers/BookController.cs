using Laptrinhweb2.Data;
using Laptrinhweb2.Models.DTO;
using Microsoft.AspNetCore.Http;
using Laptrinhweb2.Models.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Net;
using Laptrinhweb2.Repositories;

namespace Laptrinhweb2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IBookRepository _bookRepository;
        public BookController(AppDbContext dbContext, IBookRepository bookRepository)
        {
            _dbContext = dbContext;
            _bookRepository = bookRepository;
        }
        //GET https://localhost:port/api/book/get-all-books
        [HttpGet("get-all-books")]
        public IActionResult GetAllBooks()
        {
            var allBooks = _bookRepository.GetAllBooks(); 
            return Ok(allBooks);
        }

        //GET: api/books/get-book-by-id/{id}
        [HttpGet("get-book-by-id/{id}")]
        public IActionResult GetBookById([FromRoute]int id)
        {
            //get book Domain model from Db
            var bookWithIdDTO = _bookRepository.GetBookById(id);  
            return Ok(bookWithIdDTO);
        }
        //POST: api/books/add-book
        [HttpPost("add-book")]
        public IActionResult AddBook([FromBody] AddBookRequestDTO addBookRequestDTO)
        {
          var bookAdd = _bookRepository.AddBook(addBookRequestDTO);
            return Ok(bookAdd);
        }
        //PUT: api/books/update-book-by-id/{id}
        [HttpPut("update-book-by-id/{id}")]
        public ActionResult UpdateBookById(int id, [FromBody] AddBookRequestDTO bookDTO)
        {
            var updateBook = _bookRepository.UpdateBook(id, bookDTO);
            return Ok(updateBook);
        }
        //DELETE: api/books/delete-book-by-id/{id}
        [HttpDelete("delete-book-by-id/{id}")]
        public IActionResult DeleteBookById(int id)
        { 
            var deleteBook = _bookRepository.DeleteBook(id);
            return Ok(deleteBook);
        }
    }
}

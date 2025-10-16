using Laptrinhweb2.Data;
using Laptrinhweb2.Models.DTO;
using Microsoft.AspNetCore.Http;
using Laptrinhweb2.Models.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Net;
using Laptrinhweb2.Repositories;
using Laptrinhweb2.CustomActionFilter;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json;

namespace Laptrinhweb2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly IBookRepository _bookRepository;
        private readonly ILogger<BooksController> _logger;
        public BooksController(AppDbContext dbContext, IBookRepository bookRepository, ILogger<BooksController> logger)
        {
            _dbContext = dbContext;
            _bookRepository = bookRepository;
            _logger = logger;
        }
        //GET https://localhost:port/api/book/get-all-books
        [HttpGet("get-all-books")]
       
        //[Authorize(Roles = "Read")]
        public IActionResult GetAllBooks([FromQuery] string? filterOn, [FromQuery] string? filterQuery, [FromQuery] string? sortBy, [FromQuery] bool isAscending, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 100)
        {
            _logger.LogInformation("GetAll Books Action method was invoked");
            _logger.LogWarning("This is a warning log");
            _logger.LogError("This is an error log");
            //su dung reposity pattern
            var allBooks = _bookRepository.GetAllBooks(filterOn,filterQuery,sortBy,isAscending,pageNumber,pageSize);
            //debug
            _logger.LogInformation($"Finished GetAllBook request with data {JsonSerializer.Serialize(allBooks)}");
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
        //[Authorize(Roles ="Read,Write")]
        public IActionResult AddBook([FromBody] AddBookRequestDTO addBookRequestDTO)
        {
            if (!ValidateAddBook(addBookRequestDTO))
            {
                return BadRequest(ModelState);
            }
            var bookAdd = _bookRepository.AddBook(addBookRequestDTO);
            return Ok(bookAdd);
        }

        private bool ValidateAddBook(AddBookRequestDTO addBookRequestDTO)
        {
            if (addBookRequestDTO == null)
            {
                ModelState.AddModelError(nameof(addBookRequestDTO),"Please provide book data");
                return false;
            }
            if (string.IsNullOrEmpty(addBookRequestDTO.Description))
            {
                ModelState.AddModelError(nameof(addBookRequestDTO.Description),$"{nameof(addBookRequestDTO.Description)} cannot be null");
            }
            if (addBookRequestDTO.Rate < 0 || addBookRequestDTO.Rate > 5)
            {
                ModelState.AddModelError(nameof(addBookRequestDTO.Rate),$"{nameof(addBookRequestDTO.Rate)} cannot be less than 0 and more than 5");
            }
            if (ModelState.ErrorCount > 0)
            {
                return false;
            }
            return true;
        }

        //PUT: api/books/update-book-by-id/{id}
        [HttpPut("update-book-by-id/{id}")]
        [Authorize(Roles = "Read,Write")]
        public ActionResult UpdateBookById(int id, [FromBody] AddBookRequestDTO bookDTO)
        {
            var updateBook = _bookRepository.UpdateBook(id, bookDTO);
            return Ok(updateBook);
        }

        //DELETE: api/books/delete-book-by-id/{id}
        [HttpDelete("delete-book-by-id/{id}")]
        [Authorize(Roles = "Read,Write")]
        public IActionResult DeleteBookById(int id)
        { 
            var deleteBook = _bookRepository.DeleteBook(id);
            return Ok(deleteBook);
        }
    }
}

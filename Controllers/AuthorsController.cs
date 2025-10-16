using Microsoft.AspNetCore.Mvc;
using Laptrinhweb2.Repositories;
using Laptrinhweb2.Models.DTO;
using System.Runtime.CompilerServices;
using Laptrinhweb2.Models.Domain;

namespace Laptrinhweb2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly IAuthorRepository authorRepostory;
        public AuthorsController(IAuthorRepository authorRepostory)
        {
            this.authorRepostory = authorRepostory;
        }
        //GET: api/authors/get-all-authors
        [HttpGet]
        public IActionResult GetAllAuthors()
        {
            var allAuthors = authorRepostory.GetAllAuthors();
            return Ok(allAuthors);
        }
        //GET: api/authors/{id}
        [HttpGet("{id}")]
        public IActionResult GetAuthorById(int id)
        {
            var authorWithIdDTO = authorRepostory.GetAuthorById(id);
            return Ok(authorWithIdDTO);
        }
        //POST: api/authors
        [HttpPost]
        public IActionResult AddAuthor([FromBody] AddAuthorRequestDTO addAuthorRequestDTO)
        {
            var author = new Authors
            {
                FullName = addAuthorRequestDTO.FullName
            };

            var authorAdd = authorRepostory.AddAuthor(author);
            return Ok(authorAdd);
        }
        //PUT: api/authors/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateAuthor(int id, [FromBody] AuthorNoIdDTO authorNoIdDTO)
        {
            var updateAuthor = authorRepostory.UpdateAuthor(id, authorNoIdDTO);
            return Ok(updateAuthor);
        }
        //DELETE: api/authors/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteAuthor(int id)
        {
            var deleteAuthor = authorRepostory.DeleteAuthor(id);
            return Ok(deleteAuthor);
        }
    }
}

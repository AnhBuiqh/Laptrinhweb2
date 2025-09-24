using Microsoft.AspNetCore.Mvc;
using Laptrinhweb2.Repositories;
using Laptrinhweb2.Models.DTO;

namespace Laptrinhweb2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublishersController : ControllerBase
    {
        private readonly IPublisherRepository publisherRepository;
        public PublishersController(IPublisherRepository publisherRepository)
        {
            this.publisherRepository = publisherRepository;
        }
        //GET: api/publishers
        [HttpGet]
        public IActionResult GetAllPublishers()
        {
            var allPublishers = publisherRepository.GetAllPublishers();
            return Ok(allPublishers);
        }
        //GET: api/publishers/{id}
        [HttpGet("{id}")]
        public IActionResult GetPublisherById(int id)
        {
            var publisherWithIdDTO = publisherRepository.GetPublisherById(id);
            return Ok(publisherWithIdDTO);
        }
        //POST: api/publishers
        [HttpPost]
        public IActionResult AddPublisher([FromBody] AddPublisherRequestDTO addPublisherRequestDTO)
        {
            var publisherAdd = publisherRepository.AddPublisher(addPublisherRequestDTO);
            return Ok(publisherAdd);
        }
        //PUT: api/publishers/{id}
        [HttpPut("{id}")]
        public IActionResult UpdatePublisherById(int id, [FromBody] PublisherNoIdDTO publisherNoIdDTO)
        {
            var updatePublisher = publisherRepository.UpdatePublisherById(id, publisherNoIdDTO);
            return Ok(updatePublisher);
        }
        //DELETE: api/publishers/{id}
        [HttpDelete("{id}")]
        public IActionResult DeletePublisherById(int id)
        {
            var deletePublisher = publisherRepository.DeletePublisherById(id);
            return Ok(deletePublisher);
        }
    }
}

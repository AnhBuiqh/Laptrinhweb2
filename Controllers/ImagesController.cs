using Microsoft.AspNetCore.Mvc;
using Laptrinhweb2.Models.Domain;
using Laptrinhweb2.Repositories;
using Laptrinhweb2.Models.DTO;

namespace Laptrinhweb2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImagesController : ControllerBase
    {
        private readonly IImageRepository _imageRepository;
        public ImagesController(IImageRepository imageRepository)
        {
            _imageRepository = imageRepository;
        }

        [HttpPost]
        [Route("Upload")]
        public IActionResult Upload([FromForm] ImageUploadRequestDTO request)
        {
            ValidateFileUpload(request);
            if (ModelState.IsValid)
            {
                return BadRequest(ModelState);
                
            }
            if (request.File == null)
            {
                ModelState.AddModelError("File", "No file uploaded");
                return BadRequest(ModelState);
            }
            var imageDomainModel = new Image()
            {
                File = request.File,
                FileExtension = Path.GetExtension(request.File.FileName),
                FileSizeInBytes = request.File.Length,
                FileName = request.FileName,
                FileDescription = request.FileDescription
            };
            //Dung repository de upload
            _imageRepository.Upload(imageDomainModel);
            return Ok(imageDomainModel);

        }
        [HttpGet]
        public IActionResult GetAllInfoImages()
        {
            var images = _imageRepository.GetAllInfoImages();
            return Ok(images);
        }

        [HttpGet]
        [Route("Dowload")]
        public IActionResult DownloadImage(int id)
        { 
            var result = _imageRepository.DownloadFile(id);
            return File(result.Item1, result.Item2, result.Item3);
        }
        private void ValidateFileUpload(ImageUploadRequestDTO request) 
        { 
            if (request.File == null || request.File.Length == 0)
            {
                ModelState.AddModelError("File", "No file uploaded");
                return;
            }
            var allowExtensions = new string[] { ".jpg", ".jpeg", ".png" };
            if (!allowExtensions.Contains(Path.GetExtension(request.File.FileName).ToLower()))
            {
                ModelState.AddModelError("File", "Unsupported file extension");
            }
            if (request.File.Length > 10485760) //10MB
            {
                ModelState.AddModelError("file", "File size to big, please upload file < 10mb");
            }
        }
    }
}

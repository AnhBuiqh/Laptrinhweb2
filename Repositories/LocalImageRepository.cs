using Laptrinhweb2.Data;
using Laptrinhweb2.Models.Domain;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;

namespace Laptrinhweb2.Repositories
{
    public class LocalImageRepository : IImageRepository
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AppDbContext _dbContext;

        public LocalImageRepository(IWebHostEnvironment webHostEnvironment, IHttpContextAccessor httpContextAccessor, AppDbContext dbContext)
        {
            _webHostEnvironment = webHostEnvironment;
            _httpContextAccessor = httpContextAccessor;
            _dbContext = dbContext;
        }//constructor

        public (byte[], string, string) DownloadFile(int Id)
        {
            var fileById = _dbContext.Image.FirstOrDefault(x => x.Id == Id);
            if (fileById == null)
            {
                throw new FileNotFoundException("File not found");
            }
            var path = Path.Combine(_webHostEnvironment.ContentRootPath, "Image", 
                $"{fileById.FileName}{fileById.FileExtension}");
            var stream = File.ReadAllBytes(path);
            var fileName = fileById.FileName + fileById.FileExtension;
            return (stream, "application/octet-stream", fileName);
        }

        public List<Image> GetAllInfoImages()
        {
            return _dbContext.Image.ToList();
        }

        public Image Upload(Image image)
        {
            // 1. Lưu file vào thư mục Images
            var localFilePath = Path.Combine(_webHostEnvironment.ContentRootPath, "Image", 
                $"{image.FileName}{image.FileExtension}");
            using var stream = new FileStream(localFilePath, FileMode.Create);
            image.File.CopyTo(stream);

            // ví dụ: https://localhost:1234/Images/image.jpg
            var urlFilePath = $"{_httpContextAccessor.HttpContext.Request.Scheme}://{_httpContextAccessor.HttpContext.Request.Host}{_httpContextAccessor.HttpContext.Request.PathBase}/Images/{image.FileName}{image.FileExtension}";
            image.FilePath = urlFilePath;

            // 3. Thêm thông tin vào DB
            _dbContext.Image.Add(image);
            _dbContext.SaveChanges();

            return image;
        }
    }
}

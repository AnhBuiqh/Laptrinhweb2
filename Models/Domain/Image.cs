using System.ComponentModel.DataAnnotations.Schema;

namespace Laptrinhweb2.Models.Domain
{
    public class Image
    {
        public int Id { get; set; }
        [NotMapped]
        public IFormFile File { get; set; }
        public string FileName { get; set; }
        public string FileDescription { get; set; }
        public string FileExtension { get; set; } = string.Empty;//mac dinh rong
        public long FileSizeInBytes { get; set; }
        public string FilePath { get; set; }
    }
}

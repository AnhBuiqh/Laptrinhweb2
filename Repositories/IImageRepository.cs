using Laptrinhweb2.Models.Domain;
using Laptrinhweb2.Data;

namespace Laptrinhweb2.Repositories
{
    public interface IImageRepository
    {
        public Image Upload(Image image);
        public List<Image> GetAllInfoImages();
        public (byte[], string, string) DownloadFile(int id);
    }
}
  

using Laptrinhweb2.Data;
using Laptrinhweb2.Models.Domain;
using Laptrinhweb2.Models.DTO;

namespace Laptrinhweb2.Repositories
{
    public class SQLPublisherRepository : IPublisherRepository
    {
        private readonly AppDbContext dbContext;

        public SQLPublisherRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<PublisherDTO> GetAllPublishers()
        {
            var allPublishersDomain = dbContext.Publishers.ToList();
            var allPublishersDTO = new List<PublisherDTO>();
            foreach (var publisherDomain in allPublishersDomain)
            {
                allPublishersDTO.Add(new PublisherDTO()
                {
                    Id = publisherDomain.Id,
                    Name = publisherDomain.Name
                });
            }
            return allPublishersDTO;
        }

        public PublisherNoIdDTO GetPublisherById(int id)
        {
            var publisherWithIdDomain = dbContext.Publishers.FirstOrDefault(x => x.Id == id);
            if (publisherWithIdDomain != null)
            {
                var publisherWithIdDTO = new PublisherNoIdDTO
                {
                    Name = publisherWithIdDomain.Name
                };
                return publisherWithIdDTO;
            }
            return null;
        }

        public AddPublisherRequestDTO AddPublisher(AddPublisherRequestDTO addPublisherRequestDTO)
        {
            var publisherDomainModel = new Publishers
            {
                Name = addPublisherRequestDTO.Name
            };
            dbContext.Publishers.Add(publisherDomainModel);
            dbContext.SaveChanges();
            return addPublisherRequestDTO;
        }

        public PublisherNoIdDTO UpdatePublisherById(int id, PublisherNoIdDTO publisherNoIdDTO)
        {
            var publisherDomain = dbContext.Publishers.FirstOrDefault(n => n.Id == id);
            if (publisherDomain != null)
            {
                publisherDomain.Name = publisherNoIdDTO.Name;
                dbContext.SaveChanges();
                return publisherNoIdDTO;
            }
            return null;
        }

        public Publishers DeletePublisherById(int id)
        {
            var publisherDomain = dbContext.Publishers.FirstOrDefault(n => n.Id == id);
            if (publisherDomain != null)
            {
                dbContext.Publishers.Remove(publisherDomain);
                dbContext.SaveChanges();
            }
            return publisherDomain;
        }
    }
}
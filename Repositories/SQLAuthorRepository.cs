using Laptrinhweb2.Models.Domain;
using Laptrinhweb2.Models.DTO;
using Laptrinhweb2.Data;

namespace Laptrinhweb2.Repositories
{
    public class SQLAuthorRepository : IAuthorRepository
    {
        private readonly AppDbContext dbContext;
        public SQLAuthorRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public List<AuthorDTO> GetAllAuthors()
        {
            var allAuthorsDomain = dbContext.Authors.ToList();
            var allAuthorDTO = new List<AuthorDTO>();
            foreach (var authorDomain in allAuthorsDomain)
            {
                allAuthorDTO.Add(new AuthorDTO()
                {
                    Id = authorDomain.Id,
                    FullName = authorDomain.FullName
                });
            }
            return allAuthorDTO;
        }
        public AuthorNoIdDTO GetAuthorById(int id)
        {
            var authorWithIdDomain = dbContext.Authors.FirstOrDefault(x => x.Id == id);
            if (authorWithIdDomain != null)
            {
                var authorWithIdDTO = new AuthorNoIdDTO()
                {
                    FullName = authorWithIdDomain.FullName
                };
                return authorWithIdDTO;
            }
            return null;
        }
        public AddAuthorRequestDTO AddAuthor(AddAuthorRequestDTO addAuthorRequestDTO)
        {
            var authorDomainModel = new Authors()
            {
                FullName = addAuthorRequestDTO.FullName
            };
            dbContext.Authors.Add(authorDomainModel);
            dbContext.SaveChanges();
            return addAuthorRequestDTO;
        }
        public AuthorNoIdDTO UpdateAuthor(int id, AuthorNoIdDTO authorNoIdDTO)
        {
            var authorDomain = dbContext.Authors.FirstOrDefault(x => x.Id == id);
            if (authorDomain != null)
            {
                authorDomain.FullName = authorNoIdDTO.FullName;
                dbContext.SaveChanges();
                return authorNoIdDTO;
            }
            return null;
        }
        public Authors? DeleteAuthor(int id)
        {
            var authorDomain = dbContext.Authors.FirstOrDefault(x => x.Id == id);
            if (authorDomain != null)
            {
                dbContext.Authors.Remove(authorDomain);
                dbContext.SaveChanges();
            }
            return authorDomain;
        }
        public object AddAuthor(Authors author)
        {
            dbContext.Authors.Add(author);
            dbContext.SaveChanges();
            return author;
        }
    }
}

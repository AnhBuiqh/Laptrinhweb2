using Laptrinhweb2.Models.Domain;
using Laptrinhweb2.Models.DTO;

namespace Laptrinhweb2.Repositories
{
    public interface IAuthorRepostory
    {
        List<Authors> GetAllAuthors();
        Authors GetAuthorById(int id);
        Authors AddAuthor(Authors author);
        Authors UpdateAuthor(int id, Authors author);
        Authors? DeleteAuthor(int id);
    }
}

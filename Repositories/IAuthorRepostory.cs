using Laptrinhweb2.Models.Domain;
using Laptrinhweb2.Models.DTO;

namespace Laptrinhweb2.Repositories
{
    public interface IAuthorRepository
    {
        List<AuthorDTO> GetAllAuthors();
        AuthorNoIdDTO GetAuthorById(int id);
        AddAuthorRequestDTO AddAuthor(AddAuthorRequestDTO addAuthorRequestDTO);
        AuthorNoIdDTO UpdateAuthor(int id, AuthorNoIdDTO authorNoIdDTO);
        Authors? DeleteAuthor(int id);
        object AddAuthor(Authors author);
    }
}

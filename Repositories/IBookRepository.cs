using Laptrinhweb2.Models.Domain;
using Laptrinhweb2.Models.DTO;

namespace Laptrinhweb2.Repositories
{
    public interface IBookRepository
    {
        List<BookWithAuthorAndPublisherDTO> GetAllBooks();
        BookWithAuthorAndPublisherDTO GetBookById(int id);
        AddBookRequestDTO AddBook(AddBookRequestDTO bookRequest);
        AddBookRequestDTO UpdateBook(int id, AddBookRequestDTO bookRequest);
        Books? DeleteBook(int id);

    }
}

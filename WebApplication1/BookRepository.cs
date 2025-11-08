using WebApplication1.Models;

namespace WebApplication1.Services;

public class BookRepository
{
    public List<Book> GetBooks()
    {
        return new List<Book>
        {
            new Book { Id = 1, Title = "книга1", Author = "111", Year = 1 },
            new Book { Id = 2, Title = "книга2", Author = "222", Year = 2 },
            new Book { Id = 3, Title = "книга3", Author = "333", Year = 3 }
        };
    }
}
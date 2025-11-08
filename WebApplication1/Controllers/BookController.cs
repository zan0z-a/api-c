using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private readonly List<Book> books = new List<Book>
    {
        new Book { Id = 1, Title = "книга1", Author = "111", Year = 1 },
        new Book { Id = 2, Title = "книга2", Author = "222", Year = 2 },
        new Book { Id = 3, Title = "книга3", Author = "333", Year = 3 }
    };

    [HttpGet("{id}")]
    public IActionResult GetBook(int id)
    {
        var book = books.FirstOrDefault(b => b.Id == id);
        if (book == null)
            return NotFound($"Книга с ID {id} не найдена");
        return Ok(book);
    }

    [HttpGet]
    public IActionResult GetAllBooks()
    {
        return Ok(books);
    }
}
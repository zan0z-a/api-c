using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;

namespace WebApplication1.Pages;

public class BookModel : PageModel
{
    public Book? FoundBook { get; set; }
    public List<Book> AllBooks { get; set; } = new();
    public bool WasSearch { get; set; }

    public void OnGet()
    {
        // Временно создаем книги прямо здесь
        AllBooks = new List<Book>
        {
            new Book { Id = 1, Title = "книга1", Author = "111", Year = 1 },
            new Book { Id = 2, Title = "книга2", Author = "222", Year = 2 },
            new Book { Id = 3, Title = "книга3", Author = "333", Year = 3 }
        };
        
        var idString = Request.Query["id"];
        if (!string.IsNullOrEmpty(idString) && int.TryParse(idString, out int id))
        {
            WasSearch = true;
            FoundBook = AllBooks.FirstOrDefault(b => b.Id == id);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;


namespace Voicila_Cristian_Lab2.Pages.Categories;

public class IndexModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    public IReadOnlyList<Category> Items { get; private set; } = [];
    public IReadOnlyList<Book> Books { get; private set; } = [];
    public Category? Selected { get; private set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        Items = await context.Category.AsNoTracking()
            .OrderBy(item => item.CategoryName).ThenBy(item => item.ID).ToListAsync();
        if (id is null)
        {
            return Page();
        }

        Selected = Items.FirstOrDefault(item => item.ID == id);
        if (Selected is null)
        {
            return NotFound();
        }

        Books = await context.Book.AsNoTracking().Include(book => book.Author)
            .Where(book => book.BookCategories.Any(link => link.CategoryID == id))
            .OrderBy(book => book.Title).ThenBy(book => book.ID).ToListAsync();
        return Page();
    }
}

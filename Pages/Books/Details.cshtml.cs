using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;


namespace Voicila_Cristian_Lab2.Pages.Books;

public class DetailsModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    public Book Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await context.Book.AsNoTracking().Include(item => item.Author).Include(item => item.Publisher)
            .Include(item => item.BookCategories).ThenInclude(link => link.Category)
            .SingleOrDefaultAsync(item => item.ID == id);
        if (item is null)
        {
            return NotFound();
        }

        Item = item;
        return Page();
    }
}

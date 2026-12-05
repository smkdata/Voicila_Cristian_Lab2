using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;
using Voicila_Cristian_Lab2.Models.ViewModels;

namespace Voicila_Cristian_Lab2.Pages.Publishers;

public class IndexModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    public PublisherIndexData PublisherData { get; } = new();
    public Publisher? Selected { get; private set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        PublisherData.Publishers = await context.Publisher.AsNoTracking()
            .OrderBy(item => item.PublisherName).ThenBy(item => item.ID).ToListAsync();
        if (id is null)
        {
            return Page();
        }

        Selected = PublisherData.Publishers.FirstOrDefault(item => item.ID == id);
        if (Selected is null)
        {
            return NotFound();
        }

        PublisherData.Books = await context.Book.AsNoTracking().Include(book => book.Author)
            .Where(book => book.PublisherID == id)
            .OrderBy(book => book.Title).ThenBy(book => book.ID).ToListAsync();
        return Page();
    }
}

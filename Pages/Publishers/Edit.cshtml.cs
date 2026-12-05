using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;

namespace Voicila_Cristian_Lab2.Pages.Publishers;

public class EditModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    [BindProperty]
    public Publisher Item { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await context.Publisher.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        Item = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Item.ID = id;
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var item = await context.Publisher.FindAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        item.PublisherName = Item.PublisherName;
        await context.SaveChangesAsync();
        return RedirectToPage("./Index");
    }
}

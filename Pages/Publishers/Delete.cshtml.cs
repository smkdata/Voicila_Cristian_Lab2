using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;

namespace Voicila_Cristian_Lab2.Pages.Publishers;

public class DeleteModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    public Publisher Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await context.Publisher.AsNoTracking()
            .SingleOrDefaultAsync(item => item.ID == id);
        if (item is null)
        {
            return NotFound();
        }

        Item = item;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var item = await context.Publisher.FindAsync(id);
        if (item is not null)
        {
            context.Publisher.Remove(item);
            await context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}

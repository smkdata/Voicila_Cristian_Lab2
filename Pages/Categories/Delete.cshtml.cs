using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;

namespace Voicila_Cristian_Lab2.Pages.Categories;

public class DeleteModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    public Category Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await context.Category.AsNoTracking()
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
        var item = await context.Category.FindAsync(id);
        if (item is not null)
        {
            context.Category.Remove(item);
            await context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}

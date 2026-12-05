using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using AuthorEntity = Voicila_Cristian_Lab2.Models.Authors;

namespace Voicila_Cristian_Lab2.Pages.Authors;

public class DetailsModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    public AuthorEntity Item { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var item = await context.Authors.AsNoTracking()
            .SingleOrDefaultAsync(item => item.ID == id);
        if (item is null)
        {
            return NotFound();
        }

        Item = item;
        return Page();
    }
}

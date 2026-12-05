using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using AuthorEntity = Voicila_Cristian_Lab2.Models.Authors;

namespace Voicila_Cristian_Lab2.Pages.Authors;

public class IndexModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    public IList<AuthorEntity> Items { get; private set; } = new List<AuthorEntity>();
    public async Task OnGetAsync()
    {
        Items = await context.Authors.AsNoTracking().OrderBy(item => item.FirstName)
            .ThenBy(item => item.ID).ToListAsync();
    }
}

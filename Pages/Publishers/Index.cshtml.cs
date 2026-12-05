using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;


namespace Voicila_Cristian_Lab2.Pages.Publishers;

public class IndexModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    public IList<Publisher> Items { get; private set; } = new List<Publisher>();
    public async Task OnGetAsync()
    {
        Items = await context.Publisher.AsNoTracking().OrderBy(item => item.PublisherName)
            .ThenBy(item => item.ID).ToListAsync();
    }
}

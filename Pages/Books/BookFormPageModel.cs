using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;
using Voicila_Cristian_Lab2.Models;

namespace Voicila_Cristian_Lab2.Pages.Books;

public abstract class BookFormPageModel(Voicila_Cristian_Lab2Context context) : PageModel
{
    protected Voicila_Cristian_Lab2Context Context { get; } = context;

    [BindProperty]
    public Book Item { get; set; } = new() { PublishingDate = DateTime.Today };

    public SelectList AuthorOptions { get; private set; } = null!;
    public SelectList PublisherOptions { get; private set; } = null!;

    [BindProperty]
    public int[] SelectedCategories { get; set; } = [];

    public IReadOnlyList<AssignedCategoryData> CategoryOptions { get; private set; } = [];

    protected async Task LoadOptionsAsync()
    {
        AuthorOptions = new SelectList(await Context.Authors.AsNoTracking()
            .OrderBy(author => author.LastName).ThenBy(author => author.FirstName).ToListAsync(),
            "ID", "FullName", Item.AuthorID);
        PublisherOptions = new SelectList(await Context.Publisher.AsNoTracking()
            .OrderBy(publisher => publisher.PublisherName).ToListAsync(),
            "ID", "PublisherName", Item.PublisherID);
        var selected = SelectedCategories.ToHashSet();
        var categories = await Context.Category.AsNoTracking()
            .OrderBy(category => category.CategoryName).ThenBy(category => category.ID).ToListAsync();
        CategoryOptions = categories.Select(category =>
            new AssignedCategoryData(category.ID, category.CategoryName, selected.Contains(category.ID))).ToList();
    }

    protected async Task ValidateRelationshipsAsync()
    {
        if (Item.AuthorID.HasValue &&
            !await Context.Authors.AnyAsync(author => author.ID == Item.AuthorID))
        {
            ModelState.AddModelError("Item.AuthorID", "Choose an existing author.");
        }

        if (Item.PublisherID.HasValue &&
            !await Context.Publisher.AnyAsync(publisher => publisher.ID == Item.PublisherID))
        {
            ModelState.AddModelError("Item.PublisherID", "Choose an existing publisher.");
        }

        var selected = SelectedCategories.Distinct().ToArray();
        if (selected.Length != 0 &&
            await Context.Category.CountAsync(category => selected.Contains(category.ID)) != selected.Length)
        {
            ModelState.AddModelError(nameof(SelectedCategories), "Choose existing categories.");
        }
    }

    protected void UpdateBookCategories(Book book)
    {
        var selected = SelectedCategories.ToHashSet();
        foreach (var link in book.BookCategories.ToList())
        {
            if (!selected.Remove(link.CategoryID))
            {
                book.BookCategories.Remove(link);
            }
        }

        foreach (int categoryId in selected)
        {
            book.BookCategories.Add(new BookCategory { CategoryID = categoryId });
        }
    }
}

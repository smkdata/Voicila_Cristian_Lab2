using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Voicila_Cristian_Lab2.Models;

public class Category
{
    public int ID { get; set; }
    [Required, Display(Name = "Category Name")]
    public string CategoryName { get; set; } = "";

    [BindNever]
    public ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
}

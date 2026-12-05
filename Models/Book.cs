using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Voicila_Cristian_Lab2.Models
{
    public class Book
    {
        public int ID { get; set; }
        [Required, Display(Name = "Book Title")]
        public string Title { get; set; } = "";
        [Display(Name = "Author")]
        public int? AuthorID { get; set; }
        public Authors? Author { get; set; }
        [Column(TypeName = "decimal(6, 2)"), Range(typeof(decimal), "0", "9999.99")]
        public decimal Price { get; set; }
        [DataType(DataType.Date), Display(Name = "Publishing Date")]
        public DateTime PublishingDate { get; set; }
        [Display(Name = "Publisher")]
        public int? PublisherID { get; set; }
        public Publisher? Publisher { get; set; }

        [Microsoft.AspNetCore.Mvc.ModelBinding.BindNever]
        public ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
    }
}

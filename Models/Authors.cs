using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Voicila_Cristian_Lab2.Models
{
    public class Authors
    {
        public int ID { get; set; }
        [Display(Name = "First Name")]
        public string? FirstName { get; set; }
        [Required, Display(Name = "Last Name")]
        public string LastName { get; set; } = "";

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}".Trim();

        [ScaffoldColumn(false)]
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}

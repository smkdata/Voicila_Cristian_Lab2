using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Voicila_Cristian_Lab2.Models
{ 
    public class Publisher
    {
        public int ID { get; set; }
        [Required, Display(Name = "Publisher Name")]
        public string PublisherName { get; set; } = "";
        [ScaffoldColumn(false)]
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}

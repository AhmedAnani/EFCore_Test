using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace EFCore_Part1.Model
{
    public class Author
    {
        [Key]
        public int AuthorId { get; set; }

        [Required]

        public string AuthorName { get; set; }

       public ICollection<Book> books { get; set; }
    }
}

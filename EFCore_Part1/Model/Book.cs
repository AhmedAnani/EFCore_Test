using System.ComponentModel.DataAnnotations;

namespace EFCore_Part1.Model
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required]
        public string Title { get; set; }
        [Required]
        public string Description {  get; set; }

        public int AuthorId { get; set; }

        public ICollection< Author > Authors { get; set; }

    }
}

using EFCore_Part1.Model;

namespace EFCore_Part1.SeddingData
{
    public class SeddingD
    {
        public static void intialise(AppDBContext appDBContext)
        {
            if (appDBContext.Author.Any())
            {
                return;
            }

            var Author = new Author[]
            {
                new Author{AuthorName="YASSO"},
                new Author{AuthorName="YASSER" }
            };

            var Book = new Book[] {
                new Book { AuthorId = 1, Description = "afasf", Title = "fgg" },
                new Book { AuthorId = 2, Description = "sss", Title = "qq" }
            };
            appDBContext.AddRange(Author);
            appDBContext.AddRange(Book);
            appDBContext.SaveChanges();
        }
    }
}

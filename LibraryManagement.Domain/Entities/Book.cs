using System.Linq;

namespace LibraryManagement.Domain.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public required string Title { get; set; }

        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        public int? CategoryId { get; set; } // Geçici olarak nullable
        public Category? Category { get; set; }

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();

        public bool IsAvailable => !Loans.Any(l => !l.IsReturned);
    }
}


using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Persistence.Services
{
    public class LoanService : ILoanService
    {
        private readonly LibraryDbContext _context;

        public LoanService(LibraryDbContext context)
        {
            _context = context;
        }

        public List<LoanDto> GetAllLoans()
        {
            return _context.Loans
                .Include(l => l.Book)
                .ThenInclude(b => b.Author)
                .Include(l => l.User)
                .Select(l => new LoanDto
                {
                    Id = l.Id,
                    BookId = l.BookId,
                    BookTitle = l.Book.Title,
                    AuthorName = l.Book.Author.Name,
                    UserId = l.UserId,
                    UserName = l.User.Email ?? "",
                    UserFullName = (l.User.FirstName ?? "") + " " + (l.User.LastName ?? ""),
                    LoanDate = l.LoanDate,
                    DueDate = l.DueDate,
                    ReturnDate = l.ReturnDate,
                    IsReturned = l.IsReturned,
                    IsOverdue = l.IsOverdue,
                    DaysRemaining = l.IsReturned ? 0 : (int)(l.DueDate - DateTime.Now).TotalDays
                })
                .OrderByDescending(l => l.LoanDate)
                .ToList();
        }

        public List<LoanDto> GetActiveLoans()
        {
            return GetAllLoans().Where(l => !l.IsReturned).ToList();
        }

        public List<LoanDto> GetOverdueLoans()
        {
            return GetAllLoans().Where(l => !l.IsReturned && l.DaysRemaining < 0).ToList();
        }

        public List<LoanDto> GetUserLoans(string userId)
        {
            return GetAllLoans().Where(l => l.UserId == userId).ToList();
        }

        public List<LoanDto> GetUserOverdueLoans(string userId)
        {
            return GetAllLoans().Where(l => l.UserId == userId && !l.IsReturned && l.DaysRemaining < 0).ToList();
        }

        public bool CreateLoan(CreateLoanDto dto)
        {
            try
            {
                if (!IsBookAvailable(dto.BookId))
                {
                    return false;
                }

                var loan = new Loan
                {
                    BookId = dto.BookId,
                    UserId = dto.UserId,
                    LoanDate = DateTime.Now,
                    DueDate = dto.DueDate
                };

                _context.Loans.Add(loan);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool ReturnBook(int loanId)
        {
            try
            {
                var loan = _context.Loans.Find(loanId);
                if (loan != null && !loan.IsReturned)
                {
                    loan.ReturnDate = DateTime.Now;
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public bool IsBookAvailable(int bookId)
        {
            return !_context.Loans.Any(l => l.BookId == bookId && l.ReturnDate == null);
        }

        public List<BookDto> GetAvailableBooks()
        {
            // Önce tüm kitapları al
            var allBooks = _context.Books
                .Include(b => b.Author)
                .ToList();

            // Sonra müsait olanları filtrele
            var availableBooks = new List<BookDto>();
            
            foreach (var book in allBooks)
            {
                var isAvailable = !_context.Loans
                    .Any(l => l.BookId == book.Id && l.ReturnDate == null);

                if (isAvailable)
                {
                    availableBooks.Add(new BookDto
                    {
                        Id = book.Id,
                        Title = book.Title,
                        AuthorName = book.Author.Name,
                        IsAvailable = true
                    });
                }
            }

            return availableBooks;
        }
    }
}
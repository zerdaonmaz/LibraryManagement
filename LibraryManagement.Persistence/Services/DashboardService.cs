using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Persistence.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly LibraryDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardService(LibraryDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public DashboardDto GetDashboardData()
        {
            var dashboard = new DashboardDto();

            // Genel İstatistikler
            dashboard.TotalBooks = _context.Books.Count();
            dashboard.TotalAuthors = _context.Authors.Count();
            dashboard.TotalCategories = _context.Categories.Count();
            dashboard.TotalUsers = _userManager.Users.Count();

            // Kitap Durumları
            var borrowedBookIds = _context.Loans
                .Where(l => l.ReturnDate == null)
                .Select(l => l.BookId)
                .Distinct()
                .ToList();

            dashboard.BorrowedBooks = borrowedBookIds.Count;
            dashboard.AvailableBooks = dashboard.TotalBooks - dashboard.BorrowedBooks;

            // Ödünç İşlemleri
            dashboard.ActiveLoans = _context.Loans.Count(l => l.ReturnDate == null);
            dashboard.OverdueLoans = _context.Loans.Count(l => l.ReturnDate == null && l.DueDate < DateTime.Now);

            var thisMonth = DateTime.Now.Month;
            var thisYear = DateTime.Now.Year;

            dashboard.TotalLoansThisMonth = _context.Loans
                .Count(l => l.LoanDate.Month == thisMonth && l.LoanDate.Year == thisYear);

            dashboard.TotalReturnsThisMonth = _context.Loans
                .Count(l => l.ReturnDate.HasValue && 
                           l.ReturnDate.Value.Month == thisMonth && 
                           l.ReturnDate.Value.Year == thisYear);

            // En Çok Ödünç Alınan Kitaplar
            dashboard.MostBorrowedBooks = _context.Loans
                .Include(l => l.Book)
                .ThenInclude(b => b.Author)
                .GroupBy(l => new { l.Book.Title, l.Book.Author.Name })
                .Select(g => new PopularBookDto
                {
                    Title = g.Key.Title,
                    AuthorName = g.Key.Name,
                    BorrowCount = g.Count()
                })
                .OrderByDescending(x => x.BorrowCount)
                .Take(5)
                .ToList();

            // Kategori İstatistikleri
            dashboard.CategoryStats = _context.Categories
                .Select(c => new CategoryStatsDto
                {
                    CategoryName = c.Name,
                    BookCount = c.Books.Count,
                    BorrowCount = c.Books.SelectMany(b => b.Loans).Count()
                })
                .OrderByDescending(x => x.BorrowCount)
                .ToList();

            // Son Ödünç İşlemleri
            dashboard.RecentLoans = _context.Loans
                .Include(l => l.Book)
                .ThenInclude(b => b.Author)
                .Include(l => l.User)
                .Where(l => l.ReturnDate == null)
                .OrderByDescending(l => l.LoanDate)
                .Take(5)
                .Select(l => new LoanDto
                {
                    Id = l.Id,
                    BookTitle = l.Book.Title,
                    AuthorName = l.Book.Author.Name,
                    UserFullName = (l.User.FirstName ?? "") + " " + (l.User.LastName ?? ""),
                    LoanDate = l.LoanDate,
                    DueDate = l.DueDate,
                    IsOverdue = l.DueDate < DateTime.Now,
                    DaysRemaining = (int)(l.DueDate - DateTime.Now).TotalDays
                })
                .ToList();

            // Son İadeler
            dashboard.RecentReturns = _context.Loans
                .Include(l => l.Book)
                .ThenInclude(b => b.Author)
                .Include(l => l.User)
                .Where(l => l.ReturnDate != null)
                .OrderByDescending(l => l.ReturnDate)
                .Take(5)
                .Select(l => new LoanDto
                {
                    Id = l.Id,
                    BookTitle = l.Book.Title,
                    AuthorName = l.Book.Author.Name,
                    UserFullName = (l.User.FirstName ?? "") + " " + (l.User.LastName ?? ""),
                    LoanDate = l.LoanDate,
                    ReturnDate = l.ReturnDate,
                    IsReturned = true
                })
                .ToList();

            return dashboard;
        }
    }
}
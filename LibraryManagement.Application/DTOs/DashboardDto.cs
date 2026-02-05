namespace LibraryManagement.Application.DTOs
{
    public class DashboardDto
    {
        // Genel İstatistikler
        public int TotalBooks { get; set; }
        public int TotalAuthors { get; set; }
        public int TotalCategories { get; set; }
        public int TotalUsers { get; set; }

        // Kitap Durumları
        public int AvailableBooks { get; set; }
        public int BorrowedBooks { get; set; }

        // Ödünç İşlemleri
        public int ActiveLoans { get; set; }
        public int OverdueLoans { get; set; }
        public int TotalLoansThisMonth { get; set; }
        public int TotalReturnsThisMonth { get; set; }

        // En Popüler
        public List<PopularBookDto> MostBorrowedBooks { get; set; } = new List<PopularBookDto>();
        public List<CategoryStatsDto> CategoryStats { get; set; } = new List<CategoryStatsDto>();

        // Son İşlemler
        public List<LoanDto> RecentLoans { get; set; } = new List<LoanDto>();
        public List<LoanDto> RecentReturns { get; set; } = new List<LoanDto>();
    }

    public class PopularBookDto
    {
        public string Title { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public int BorrowCount { get; set; }
    }

    public class CategoryStatsDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public int BookCount { get; set; }
        public int BorrowCount { get; set; }
    }
}
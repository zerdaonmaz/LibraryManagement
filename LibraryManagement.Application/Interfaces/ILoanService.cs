using LibraryManagement.Application.DTOs;

namespace LibraryManagement.Application.Interfaces
{
    public interface ILoanService
    {
        List<LoanDto> GetAllLoans();
        List<LoanDto> GetActiveLoans();
        List<LoanDto> GetOverdueLoans();
        List<LoanDto> GetUserLoans(string userId);
        List<LoanDto> GetUserOverdueLoans(string userId);
        bool CreateLoan(CreateLoanDto dto);
        bool ReturnBook(int loanId);
        bool IsBookAvailable(int bookId);
        List<BookDto> GetAvailableBooks();
    }
}
namespace LibraryManagement.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendPasswordEmailAsync(string email, string fullName, string password);
        Task SendWelcomeEmailAsync(string email, string fullName);
    }
}
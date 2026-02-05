namespace LibraryManagement.Application.Interfaces
{
    public interface IPasswordService
    {
        string GenerateSecurePassword(int length = 12);
        bool IsPasswordStrong(string password);
    }
}
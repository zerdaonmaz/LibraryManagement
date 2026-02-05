using Microsoft.AspNetCore.Identity;

namespace LibraryManagement.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();

        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
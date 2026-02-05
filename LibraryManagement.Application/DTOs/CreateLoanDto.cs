using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Application.DTOs
{
    public class CreateLoanDto
    {
        [Required(ErrorMessage = "Kitap seçimi gereklidir.")]
        [Display(Name = "Kitap")]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Kullanıcı seçimi gereklidir.")]
        [Display(Name = "Kullanıcı")]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "İade tarihi gereklidir.")]
        [Display(Name = "İade Tarihi")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(14);
    }
}
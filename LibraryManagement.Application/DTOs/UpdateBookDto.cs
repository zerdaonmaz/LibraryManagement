using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Application.DTOs
{
    public class UpdateBookDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kitap adı gereklidir.")]
        [Display(Name = "Kitap Adı")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yazar adı gereklidir.")]
        [Display(Name = "Yazar Adı")]
        public string AuthorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori seçimi gereklidir.")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        public int AuthorId { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Application.DTOs
{
    public class BookSearchDto
    {
        [Display(Name = "Kitap Adı")]
        public string? Title { get; set; }

        [Display(Name = "Yazar Adı")]
        public string? AuthorName { get; set; }

        [Display(Name = "Kategori")]
        public int? CategoryId { get; set; }

        [Display(Name = "Durum")]
        public bool? IsAvailable { get; set; }
    }
}
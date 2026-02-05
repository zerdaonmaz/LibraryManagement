using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Linq;


namespace LibraryManagement.Persistence.Services
{
    public class BookService : IBookService
    {
        private readonly LibraryDbContext _context;

        public BookService(LibraryDbContext context)
        {
            _context = context;
        }

        public List<BookDto> GetAll()
        {
            // Önce kitapları al
            var books = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .ToList();

            // Sonra her kitap için müsaitlik durumunu kontrol et
            var bookDtos = new List<BookDto>();
            
            foreach (var book in books)
            {
                var isAvailable = !_context.Loans
                    .Any(l => l.BookId == book.Id && l.ReturnDate == null);

                bookDtos.Add(new BookDto
                {
                    Id = book.Id,
                    Title = book.Title,
                    AuthorName = book.Author.Name,
                    CategoryName = book.Category?.Name ?? "Kategori Yok",
                    IsAvailable = isAvailable
                });
            }

            return bookDtos;
        }

        public BookDto GetById(int id)
        {
            var book = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Where(b => b.Id == id)
                .Select(b => new BookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    AuthorName = b.Author.Name,
                    CategoryName = b.Category.Name
                })
                .FirstOrDefault();

            return book;
        }

        public List<CategoryDto> GetCategories()
        {
            return _context.Categories
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description
                })
                .ToList();
        }

        public List<BookDto> Search(BookSearchDto searchDto)
        {
            // Önce tüm kitapları al
            var books = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .AsQueryable();

            // Filtreleme uygula
            if (!string.IsNullOrEmpty(searchDto.Title))
            {
                books = books.Where(b => b.Title.Contains(searchDto.Title));
            }

            if (!string.IsNullOrEmpty(searchDto.AuthorName))
            {
                books = books.Where(b => b.Author.Name.Contains(searchDto.AuthorName));
            }

            if (searchDto.CategoryId.HasValue && searchDto.CategoryId > 0)
            {
                books = books.Where(b => b.CategoryId == searchDto.CategoryId);
            }

            var bookList = books.ToList();

            // Sonra her kitap için müsaitlik durumunu kontrol et ve filtreleme uygula
            var bookDtos = new List<BookDto>();
            
            foreach (var book in bookList)
            {
                var isAvailable = !_context.Loans
                    .Any(l => l.BookId == book.Id && l.ReturnDate == null);

                // Müsaitlik filtresi
                if (searchDto.IsAvailable.HasValue && searchDto.IsAvailable.Value != isAvailable)
                {
                    continue;
                }

                bookDtos.Add(new BookDto
                {
                    Id = book.Id,
                    Title = book.Title,
                    AuthorName = book.Author.Name,
                    CategoryName = book.Category?.Name ?? "Kategori Yok",
                    IsAvailable = isAvailable
                });
            }

            return bookDtos;
        }

        // ⬇️ ŞİMDİ EKLEYECEĞİMİZ KISIM
        public void Create(CreateBookDto dto)
        {
            var author = new Author
            {
                Name = dto.AuthorName
            };

            var book = new Book
            {
                Title = dto.Title,
                Author = author,
                CategoryId = dto.CategoryId > 0 ? dto.CategoryId : null
            };

            _context.Authors.Add(author);
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public void Update(UpdateBookDto dto)
        {
            var book = _context.Books.Find(dto.Id);
            if (book != null)
            {
                book.Title = dto.Title;
                
                // Author güncelleme
                var author = _context.Authors.Find(book.AuthorId);
                if (author != null)
                {
                    author.Name = dto.AuthorName;
                }

                _context.SaveChanges();
            }
        }
        public void Delete(int id)
        {
            var book = _context.Books.Find(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
        }

    }
}

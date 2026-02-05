using LibraryManagement.Application.DTOs;

namespace LibraryManagement.Application.Interfaces
{
    public interface IBookService
    {
        List<BookDto> GetAll();
        List<BookDto> Search(BookSearchDto searchDto);
        List<CategoryDto> GetCategories();
        BookDto GetById(int id);
        void Create(CreateBookDto dto);
        void Update(UpdateBookDto dto);
        void Delete(int id);
    }
}


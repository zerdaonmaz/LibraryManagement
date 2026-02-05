using LibraryManagement.Application.DTOs;

namespace LibraryManagement.Application.Interfaces
{
    public interface ICategoryService
    {
        List<CategoryDto> GetAll();
        CategoryDto? GetById(int id);
        void Create(string name, string? description = null);
        void Update(int id, string name, string? description = null);
        void Delete(int id);
    }
}
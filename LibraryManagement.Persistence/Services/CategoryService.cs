using LibraryManagement.Application.DTOs;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Persistence.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly LibraryDbContext _context;

        public CategoryService(LibraryDbContext context)
        {
            _context = context;
        }

        public List<CategoryDto> GetAll()
        {
            return _context.Categories
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    BookCount = c.Books.Count
                })
                .ToList();
        }

        public CategoryDto? GetById(int id)
        {
            return _context.Categories
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    BookCount = c.Books.Count
                })
                .FirstOrDefault();
        }

        public void Create(string name, string? description = null)
        {
            var category = new Category
            {
                Name = name,
                Description = description
            };

            _context.Categories.Add(category);
            _context.SaveChanges();
        }

        public void Update(int id, string name, string? description = null)
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                category.Name = name;
                category.Description = description;
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
        }
    }
}
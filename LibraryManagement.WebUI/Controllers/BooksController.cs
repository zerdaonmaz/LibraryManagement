using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Application.DTOs;

[Authorize]
public class BooksController : Controller
{

    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    public IActionResult Index(BookSearchDto? searchDto)
    {
        List<BookDto> books;
        
        if (searchDto != null && (
            !string.IsNullOrEmpty(searchDto.Title) ||
            !string.IsNullOrEmpty(searchDto.AuthorName) ||
            searchDto.CategoryId.HasValue ||
            searchDto.IsAvailable.HasValue))
        {
            books = _bookService.Search(searchDto);
            ViewBag.IsSearchResult = true;
        }
        else
        {
            books = _bookService.GetAll();
            searchDto = new BookSearchDto();
        }

        // Arama formu için kategoriler
        var categories = _bookService.GetCategories();
        ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "Id", "Name");
        ViewBag.SearchDto = searchDto;

        return View(books);
    }
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        var categories = _bookService.GetCategories();
        ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "Id", "Name");
        return View();
    }
    
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Create(CreateBookDto dto)
    {
        if (!ModelState.IsValid)
        {
            var categories = _bookService.GetCategories();
            ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "Id", "Name");
            return View(dto);
        }

        _bookService.Create(dto);
        return RedirectToAction("Index");
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult Edit(int id)
    {
        var book = _bookService.GetById(id);
        if (book == null)
        {
            return NotFound();
        }

        var categories = _bookService.GetCategories();
        ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "Id", "Name");

        var updateDto = new UpdateBookDto
        {
            Id = book.Id,
            Title = book.Title,
            AuthorName = book.AuthorName,
            CategoryId = 1 // Varsayılan kategori
        };

        return View(updateDto);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Edit(UpdateBookDto dto)
    {
        if (!ModelState.IsValid)
        {
            var categories = _bookService.GetCategories();
            ViewBag.Categories = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(categories, "Id", "Name");
            return View(dto);
        }

        _bookService.Update(dto);
        return RedirectToAction("Index");
    }
    
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        _bookService.Delete(id);
        return RedirectToAction("Index");
    }


}

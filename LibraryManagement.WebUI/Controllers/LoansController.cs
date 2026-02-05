using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Application.DTOs;
using LibraryManagement.Domain.Entities;

[Authorize]
public class LoansController : Controller
{
    private readonly ILoanService _loanService;
    private readonly IBookService _bookService;
    private readonly UserManager<ApplicationUser> _userManager;

    public LoansController(ILoanService loanService, IBookService bookService, UserManager<ApplicationUser> userManager)
    {
        _loanService = loanService;
        _bookService = bookService;
        _userManager = userManager;
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Index()
    {
        var loans = _loanService.GetAllLoans();
        return View(loans);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Active()
    {
        var activeLoans = _loanService.GetActiveLoans();
        return View("Index", activeLoans);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult Overdue()
    {
        var overdueLoans = _loanService.GetOverdueLoans();
        ViewBag.PageTitle = "Geciken Kitaplar";
        ViewBag.ShowOverdueAlert = true;
        return View("Index", overdueLoans);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(int? bookId)
    {
        var availableBooks = _loanService.GetAvailableBooks();
        var users = _userManager.Users.ToList();

        ViewBag.Books = new SelectList(availableBooks, "Id", "Title", bookId);
        ViewBag.Users = new SelectList(users, "Id", "Email");

        var model = new CreateLoanDto();
        if (bookId.HasValue)
        {
            model.BookId = bookId.Value;
        }

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Create(CreateLoanDto dto)
    {
        if (!ModelState.IsValid)
        {
            var availableBooks = _loanService.GetAvailableBooks();
            var users = _userManager.Users.ToList();
            ViewBag.Books = new SelectList(availableBooks, "Id", "Title");
            ViewBag.Users = new SelectList(users, "Id", "Email");
            return View(dto);
        }

        var success = _loanService.CreateLoan(dto);
        if (success)
        {
            TempData["SuccessMessage"] = "Kitap başarıyla ödünç verildi.";
            return RedirectToAction("Index");
        }

        TempData["ErrorMessage"] = "Kitap ödünç verilemedi. Kitap müsait olmayabilir.";
        return RedirectToAction("Create");
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Return(int id)
    {
        var success = _loanService.ReturnBook(id);
        if (success)
        {
            TempData["SuccessMessage"] = "Kitap başarıyla iade edildi.";
        }
        else
        {
            TempData["ErrorMessage"] = "Kitap iade edilemedi.";
        }

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> MyLoans()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        var userLoans = _loanService.GetUserLoans(user.Id);
        return View(userLoans);
    }
}
using LibraryManagement.Application.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.WebUI.ViewComponents
{
    public class OverdueWarningViewComponent : ViewComponent
    {
        private readonly ILoanService _loanService;
        private readonly UserManager<ApplicationUser> _userManager;

        public OverdueWarningViewComponent(ILoanService loanService, UserManager<ApplicationUser> userManager)
        {
            _loanService = loanService;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Content("");
            }

            var user = await _userManager.GetUserAsync(HttpContext.User);
            if (user == null)
            {
                return Content("");
            }

            var overdueLoans = _loanService.GetUserOverdueLoans(user.Id);
            
            return View(overdueLoans);
        }
    }
}
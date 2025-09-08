using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using LibrarySystem.Services;
using LibrarySystem.Core.Models;
using System.Security.Claims;
using System.Linq;

namespace LibrarySystem.Controllers
{
    [Authorize(Roles = "Reader")]
    public class MyLoansController : Controller
    {
        private readonly LoanService _loanService;

        public MyLoansController(LoanService loanService)
        {
            _loanService = loanService;
        }

        public IActionResult Index()
        {
            var readerIdClaim = User.FindFirst("ReaderId")?.Value;
            if (string.IsNullOrEmpty(readerIdClaim) || !int.TryParse(readerIdClaim, out int readerId))
            {
                return BadRequest("Błąd identyfikacji czytelnika");
            }

            var allLoans = _loanService.GetAllLoans();
            var myLoans = allLoans.Where(l => l.ReaderId == readerId).ToList();

            return View(myLoans);
        }

        public IActionResult Active()
        {
            var readerIdClaim = User.FindFirst("ReaderId")?.Value;
            if (string.IsNullOrEmpty(readerIdClaim) || !int.TryParse(readerIdClaim, out int readerId))
            {
                return BadRequest("Błąd identyfikacji czytelnika");
            }

            var activeLoans = _loanService.GetActiveLoans();
            var myActiveLoans = activeLoans.Where(l => l.ReaderId == readerId).ToList();

            return View(myActiveLoans);
        }
    }
}
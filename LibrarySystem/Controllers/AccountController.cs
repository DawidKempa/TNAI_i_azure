using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Threading.Tasks;
using LibrarySystem.Services;
using LibrarySystem.ViewModels;
using LibrarySystem.Core.Models;
using System.Collections.Generic;

namespace LibrarySystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthService _authService;

        public AccountController(AuthService authService)
        {
            _authService = authService;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            
            var user = _authService.Authenticate(model.Email, model.Password);
            if (user == null)
            {
                ModelState.AddModelError("", "Nieprawidłowy email lub hasło");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim(ClaimTypes.Role, user.Role ?? UserRoles.Librarian),
            };

            if (user.Role == UserRoles.Reader && user.ReaderId.HasValue)
            {
                claims.Add(new Claim("ReaderId", user.ReaderId.Value.ToString()));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (model.UserType == "Reader" && string.IsNullOrWhiteSpace(model.CardNumber))
            {
                ModelState.AddModelError("CardNumber", "Numer karty bibliotecznej jest wymagany dla czytelników");
            }

            if (model.UserType != "Reader")
            {
                model.CardNumber = null;
            }

            if (!ModelState.IsValid)
                return View(model);

            User user;
            
            if (model.UserType == "Reader")
            {
                user = _authService.RegisterReader(model.Email, model.Password, 
                    model.FirstName, model.LastName, model.CardNumber);
            }
            else
            {
                user = _authService.RegisterLibrarian(model.Email, model.Password, 
                    model.FirstName, model.LastName);
            }

            if (user == null)
            {
                ModelState.AddModelError("", "Email jest już zajęty lub numer karty jest już używany");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim(ClaimTypes.Role, user.Role ?? UserRoles.Librarian),
            };

            if (user.Role == UserRoles.Reader && user.ReaderId.HasValue)
            {
                claims.Add(new Claim("ReaderId", user.ReaderId.Value.ToString()));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult RegisterReader()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterReader(ReaderRegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _authService.RegisterReader(model.Email, model.Password, 
                model.FirstName, model.LastName, model.CardNumber);

            if (user == null)
            {
                ModelState.AddModelError("", "Email jest już zajęty lub numer karty jest już używany");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim(ClaimTypes.Role, user.Role ?? UserRoles.Reader),
            };

            if (user.ReaderId.HasValue)
            {
                claims.Add(new Claim("ReaderId", user.ReaderId.Value.ToString()));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}
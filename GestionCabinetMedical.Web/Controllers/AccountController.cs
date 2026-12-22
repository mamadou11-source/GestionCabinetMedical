using GestionCabinetMedical.BLL.Managers;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace GestionCabinetMedical.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly AuthentificationManager _authManager = new AuthentificationManager();

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string nomUtilisateur, string motDePasse)
        {
            if (!_authManager.Authentifier(nomUtilisateur, motDePasse, out string role))
            {
                ViewBag.Erreur = "Nom d'utilisateur ou mot de passe incorrect.";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, nomUtilisateur),
                new Claim(ClaimTypes.Role, role)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
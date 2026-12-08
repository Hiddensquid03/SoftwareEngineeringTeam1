using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace SEWebApp.Controllers
{
    public class HomeController : Controller
    {
        // GET: / or /Home/Index
        [HttpGet]
        public IActionResult Index()
        {
            return View(); // Looks for Views/Home/Index.cshtml
        }

        // POST: /Home/Login

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string username, string password)
        {
            string? role = null;

            // Check the demonstration login credentials.
            if (username == "admin" && password == "password")
            {
                role = "Staff";
            }
            else if (username == "customer" && password == "password")
            {
                role = "Customer";
            }

            // Reject invalid login details.
            if (role == null)
            {
                ViewBag.Error = "Invalid username or password.";
                return View("Index");
            }

            // Create the logged-in user's identity.
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, username),
        new Claim(ClaimTypes.Role, role)
    };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            // Save the authentication session in a cookie.
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            // Redirect to the correct page.
            return RedirectToAction("Index", role);
        }
    }
}

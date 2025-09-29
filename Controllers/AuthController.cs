using Microsoft.AspNetCore.Mvc;

namespace AT.Controllers;

public class AuthController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username, string password)
    {
        if (username == "admin" && password == "admin123")
        {
            HttpContext.Session.SetString("Logado", "Sim");
            return RedirectToAction("Index", "Home");
        }

        ViewData["Erro"] = "Usuário ou senha inválidos!";
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}
using Microsoft.AspNetCore.Mvc;

namespace AT.Controllers;

public class LogController : Controller
{
    public IActionResult Index(string? operacao)
    {
        if (!string.IsNullOrEmpty(operacao))
        {
            Action<string> logMulticast = LogToConsole;
            logMulticast += LogToFile;
            logMulticast += LogToMemory;
            
            string mensagem = $"Operação: {operacao} - {DateTime.Now}";
            logMulticast(mensagem);

            ViewData["Mensagem"] = "Log registrado!";
        }

        return View();
    }

    private void LogToConsole(string mensagem)
    {
        Console.WriteLine($"[CONSOLE] {mensagem}");
    }

    private void LogToFile(string mensagem)
    {
        Console.WriteLine($"[ARQUIVO] {mensagem}");
    }

    private void LogToMemory(string mensagem)
    {
        Console.WriteLine($"[MEMÓRIA] {mensagem}");
    }
}
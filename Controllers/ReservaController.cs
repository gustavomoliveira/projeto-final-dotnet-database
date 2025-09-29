using AT.Models;
using Microsoft.AspNetCore.Mvc;

namespace AT.Controllers;

public class ReservaController : Controller
{
    public ReservaController()
    {
        Reserva.CapacityReached += LogAlert;
    }

    public IActionResult Index(int? reservas, int? capacidade, string? pacote)
    {
        if (reservas.HasValue && capacidade.HasValue && !string.IsNullOrEmpty(pacote))
        {
            Reserva.CheckCapacity(reservas.Value, capacidade.Value, pacote);
            
            ViewData["Mensagem"] = $"Verificação realizada: {reservas} reservas de {capacidade} vagas";
        }
        
        return View();
    }
    
    private void LogAlert(string message)
    {
        Console.WriteLine($"[EVENTO] {message}");
    }
}
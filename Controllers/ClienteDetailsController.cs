using Microsoft.AspNetCore.Mvc;
using AT.Data;

namespace AT.Controllers;

public class ClienteDetailsController : Controller
{
    private readonly TurismoContext _context;

    public ClienteDetailsController(TurismoContext context)
    {
        _context = context;
    }
    
    public IActionResult Index(int? id)
    {
        if (!id.HasValue)
        {
            ViewData["Erro"] = "ID do cliente é obrigatório";
            return View();
        }

        var cliente = _context.Clientes.Find(id.Value);
        
        if (cliente == null)
        {
            ViewData["Erro"] = $"Cliente com ID {id} não encontrado";
            return View();
        }

        ViewData["ClienteId"] = cliente.Id;
        ViewData["ClienteNome"] = cliente.Nome;
        ViewData["ClienteEmail"] = cliente.Email;
        
        return View();
    }
}
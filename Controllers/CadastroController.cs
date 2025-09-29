using AT.Models;
using AT.Data;
using Microsoft.AspNetCore.Mvc;

namespace AT.Controllers;

public class CadastroController : Controller
{
    private readonly TurismoContext _context;

    public CadastroController(TurismoContext context)
    {
        _context = context;
    }

    public IActionResult CreateReserva(int? clienteId, int? pacoteId, DateTime? dataReserva)
    {
        if (HttpContext.Session.GetString("Logado") != "Sim")
            return RedirectToAction("Login", "Auth");
        
        if (clienteId.HasValue && pacoteId.HasValue && dataReserva.HasValue)
        {
            if (clienteId.Value <= 0 || pacoteId.Value <= 0)
            {
                ViewData["Erro"] = "Cliente ID e Pacote ID são obrigatórios e devem ser maiores que zero";
                return View();
            }
            
            var reserva = new Reserva
            {
                ClienteId = clienteId.Value,
                PacoteTuristicoId = pacoteId.Value,
                DataReserva = dataReserva.Value
            };
            
            _context.Reservas.Add(reserva);
            _context.SaveChanges();
            
            ViewData["Sucesso"] = "Reserva cadastrada com sucesso!";
            ViewData["ClienteId"] = clienteId;
            ViewData["PacoteId"] = pacoteId;
            ViewData["DataReserva"] = dataReserva.Value.ToString("dd/MM/yyyy");
            ViewData["ReservaId"] = reserva.Id;
        }
        
        return View();
    }
    
    public IActionResult CreatePacoteTuristico(string? titulo, DateTime? dataInicio, int? capacidade, decimal? preco)
    {
        if (HttpContext.Session.GetString("Logado") != "Sim")
            return RedirectToAction("Login", "Auth");
        
        if (!string.IsNullOrEmpty(titulo) && dataInicio.HasValue && capacidade.HasValue && preco.HasValue)
        {
            if (titulo.Length < 3)
            {
                ViewData["Erro"] = "Título deve ter pelo menos 3 caracteres";
                return View();
            }
            
            var pacote = new PacoteTuristico
            {
                Titulo = titulo,
                DataInicio = dataInicio.Value,
                CapacidadeMaxima = capacidade.Value,
                Preco = preco.Value
            };
            
            _context.PacotesTuristicos.Add(pacote);
            _context.SaveChanges();
            
            ViewData["Sucesso"] = "Pacote Turístico cadastrado com sucesso!";
            ViewData["Titulo"] = titulo;
            ViewData["DataInicio"] = dataInicio.Value.ToString("dd/MM/yyyy");
            ViewData["Capacidade"] = capacidade;
            ViewData["Preco"] = preco;
            ViewData["PacoteId"] = pacote.Id;
        }
        
        return View();
    }
    
    public IActionResult CreateCliente(string? nome, string? email)
    {
        if (HttpContext.Session.GetString("Logado") != "Sim")
            return RedirectToAction("Login", "Auth");
        
        if (!string.IsNullOrEmpty(nome) && !string.IsNullOrEmpty(email))
        {
            if (nome.Length < 2)
            {
                ViewData["Erro"] = "Nome deve ter pelo menos 2 caracteres";
                return View();
            }
        
            if (nome.Length > 50)
            {
                ViewData["Erro"] = "Nome não pode ter mais de 50 caracteres";
                return View();
            }
        
            if (!email.Contains("@"))
            {
                ViewData["Erro"] = "Email deve ter formato válido";
                return View();
            }
            
            var cliente = new Cliente 
            { 
                Nome = nome, 
                Email = email 
            };
        
            _context.Clientes.Add(cliente);
            _context.SaveChanges();
        
            ViewData["Sucesso"] = "Cliente cadastrado com sucesso!";
            ViewData["Nome"] = nome;
            ViewData["Email"] = email;
            ViewData["ClienteId"] = cliente.Id;
        }
    
        return View();
    }
}
using Microsoft.AspNetCore.Mvc;

namespace AT.Controllers;

public class DescontoController : Controller
{
    public delegate decimal CalculateDelegate(decimal valor);

    public IActionResult Index(decimal? preco)
    {
        if (preco.HasValue)
        {
            static decimal AplicarDesconto(decimal valor)
            {
                return valor * 0.9m;
            }
            
            CalculateDelegate calculadora = AplicarDesconto;
            
            ViewData["PrecoOriginal"] = preco;
            ViewData["PrecoComDesconto"] = calculadora(preco.Value);
            ViewData["ValorDesconto"] = preco - calculadora(preco.Value);
        }
        
        return View();
    }
    
    public IActionResult CalcularPacote(int? numeroDias, decimal? valorDiaria)
    {
        if (numeroDias.HasValue && valorDiaria.HasValue)
        {
            Func<int, decimal, decimal> calcularValorTotal = (dias, diaria) => dias * diaria;
            
            decimal valorTotal = calcularValorTotal(numeroDias.Value, valorDiaria.Value);
            
            ViewData["NumeroDias"] = numeroDias;
            ViewData["ValorDiaria"] = valorDiaria;
            ViewData["ValorTotal"] = valorTotal;
        }
        
        return View();
    }
}
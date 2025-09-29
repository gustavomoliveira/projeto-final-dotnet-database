using Microsoft.AspNetCore.Mvc;

namespace AT.Controllers;

public class NotasController : Controller
{
    public IActionResult ViewNotes(string? titulo, string? conteudo, string? arquivo)
    {
        string filesPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files");
        
        if (!Directory.Exists(filesPath))
        {
            Directory.CreateDirectory(filesPath);
        }
        
        if (!string.IsNullOrEmpty(titulo) && !string.IsNullOrEmpty(conteudo))
        {
            string nomeArquivo = titulo.Replace(" ", "_") + ".txt";
            string filePath = Path.Combine(filesPath, nomeArquivo);
            System.IO.File.WriteAllText(filePath, conteudo);
            
            ViewData["Sucesso"] = "Nota salva com sucesso!";
        }
        
        var arquivos = Directory.GetFiles(filesPath, "*.txt")
            .Select(Path.GetFileName)
            .ToList();
        ViewData["Arquivos"] = arquivos;
        
        if (!string.IsNullOrEmpty(arquivo))
        {
            string filePath = Path.Combine(filesPath, arquivo);
            if (System.IO.File.Exists(filePath))
            {
                ViewData["ArquivoSelecionado"] = arquivo;
                ViewData["Conteudo"] = System.IO.File.ReadAllText(filePath);
            }
        }
        
        return View();
    }
}
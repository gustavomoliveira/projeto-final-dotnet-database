using System.ComponentModel.DataAnnotations;

namespace AT.Models;

public class PacoteTuristico
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Título é obrigatório")]
    [MinLength(3, ErrorMessage = "Título deve ter pelo menos 3 caracteres")]
    [Display(Name = "Título")]
    public string Titulo { get; set; }
    
    [Required(ErrorMessage = "Data de início é obrigatória")]
    [Display(Name = "Data de Início")]
    [DataType(DataType.Date)]
    public DateTime DataInicio { get; set; }
    
    [Required(ErrorMessage = "Capacidade máxima é obrigatória")]
    [Range(1, 100, ErrorMessage = "Capacidade deve ser entre 1 e 100")]
    [Display(Name = "Capacidade Máxima")]
    public int CapacidadeMaxima { get; set; }
    
    [Required(ErrorMessage = "Preço é obrigatório")]
    [Range(0.01, 10000, ErrorMessage = "Preço deve ser maior que zero")]
    [Display(Name = "Preço")]
    public decimal Preco { get; set; }
    
    public DateTime? DeletedAt { get; set; }
    public List<Destino>? Destinos { get; set; }
}
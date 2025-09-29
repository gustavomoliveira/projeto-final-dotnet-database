using System.ComponentModel.DataAnnotations;

namespace AT.Models;

public class Cliente
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Nome é obrigatório")]
    [MinLength(2, ErrorMessage = "Nome deve ter pelo menos 2 caracteres")]
    [StringLength(50, ErrorMessage = "Nome não pode ter mais de 50 caracteres")]
    public string Nome { get; set; }
    
    [Required(ErrorMessage = "Email é obrigatório")]
    [EmailAddress(ErrorMessage = "Email deve ter formato válido")]
    public string Email { get; set; }
    
    public List<Reserva> Reservas { get; set; } = new List<Reserva>();
}
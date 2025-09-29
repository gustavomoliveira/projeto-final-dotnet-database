using System.ComponentModel.DataAnnotations;

namespace AT.Models;

public class Reserva
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Cliente é obrigatório")]
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; }
    
    [Required(ErrorMessage = "Pacote Turístico é obrigatório")]
    public int PacoteTuristicoId { get; set; }
    public PacoteTuristico PacoteTuristico { get; set; }
    
    [Required(ErrorMessage = "Data da reserva é obrigatória")]
    public DateTime DataReserva { get; set; }
    
    public static event Action<string> CapacityReached;
    
    public static void CheckCapacity(int reservas, int capacidade, string pacote)
    {
        if (reservas > capacidade)
        {
            CapacityReached?.Invoke($"Limite ultrapassado no {pacote}!");
        }
    }
}
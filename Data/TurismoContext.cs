using AT.Models;
using Microsoft.EntityFrameworkCore;

namespace AT.Data;

public class TurismoContext : DbContext
{
    public TurismoContext(DbContextOptions<TurismoContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Destino> Destinos { get; set; }
    public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
    public DbSet<Reserva> Reservas { get; set; }
}

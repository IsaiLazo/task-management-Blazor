using Microsoft.EntityFrameworkCore;
using GestionTareasNativo.Models;

namespace GestionTareasNativo.Data;

public class AppDbContext : DbContext
{
    // El DBSet representa la tabla "Tareas" en la base de datos
    public DbSet<Tarea> Tareas { get; set; } = null!;

    // Constructor que recibirá la configuración de la ruta del archivo
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        // Esto le dice a EF que cree automáticamente la base de datos
        // en el teléfono si aún no existe al arrancar la app.
        Database.EnsureCreated();
    }
}

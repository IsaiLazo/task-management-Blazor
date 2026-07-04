namespace GestionTareasNativo.Models;

public record Tarea
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public EstadoTarea Estado { get; set; } = EstadoTarea.Pendiente;
    public DateTime FechaCreacion { get; init; } = DateTime.Now;
}

public enum EstadoTarea
{
    Pendiente,
    EnProceso,
    Completada
}

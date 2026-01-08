namespace Codice.Core.Domain;

public enum EstadoAsistencia { Presente, Ausente, Justificado }

public class Asistencia
{
    public int Id { get; set; }
    public int MatriculaId { get; set; }
    public DateTime Fecha { get; set; }
    public EstadoAsistencia Estado { get; set; }

    public void Marcar(EstadoAsistencia estado) => Estado = estado;
}

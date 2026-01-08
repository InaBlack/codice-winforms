namespace Codice.Core.Domain;

public class Matricula
{
    public int Id { get; set; }
    public int EstudianteId { get; set; }
    public int AsignaturaId { get; set; }
    public int Anio { get; set; }
    public int Semestre { get; set; } // 1 o 2
}

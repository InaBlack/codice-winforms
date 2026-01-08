namespace Codice.Core.Domain;

public class Asignatura
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Docente { get; set; } = string.Empty;
}

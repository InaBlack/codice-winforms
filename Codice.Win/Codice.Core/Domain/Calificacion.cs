namespace Codice.Core.Domain;

public class Calificacion
{
    public int Id { get; set; }
    public int MatriculaId { get; set; }
    public string Evaluacion { get; set; } = string.Empty;
    public decimal Nota { get; set; } // 1.0 .. 7.0

    public bool EsValida() => Nota >= 1.0m && Nota <= 7.0m;
}

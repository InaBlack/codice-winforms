using Codice.Core.Domain;

namespace Codice.Core.Services;

public class NotaService
{
    public bool EsNotaValida(decimal nota) => nota >= 1.0m && nota <= 7.0m;

    public decimal CalcularPromedio(IEnumerable<Calificacion> notas)
    {
        var lista = notas?.ToList() ?? new List<Calificacion>();
        if (!lista.Any()) return 0m;
        return Math.Round(lista.Average(n => n.Nota), 2);
    }
}

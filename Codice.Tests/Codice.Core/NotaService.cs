// Codice.Core/NotaService.cs
using System;
using System.Collections.Generic;
using System.Linq;

namespace Codice.Core
{
    public static class NotaService
    {
        public static bool EsNotaValida(decimal nota) => nota >= 1.0m && nota <= 7.0m;

        public static decimal CalcularPromedio(IEnumerable<decimal> notas)
        {
            var lista = notas?.ToList() ?? new List<decimal>();
            if (!lista.Any() || !lista.All(EsNotaValida))
                throw new ArgumentException("Notas inválidas");

            return Math.Round(lista.Average(), 2);
        }
    }
}

 
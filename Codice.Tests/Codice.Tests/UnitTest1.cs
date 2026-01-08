// Codice.Tests/NotaServiceTests.cs
using Codice.Core;
using Xunit;

namespace Codice.Tests
{
    public class NotaServiceTests
    {
        [Fact]
        public void EsNotaValida_NotaDentroDeRango_True()
        {
            Assert.True(NotaService.EsNotaValida(6.5m));
        }

        [Fact]
        public void EsNotaValida_NotaFueraDeRango_False()
        {
            Assert.False(NotaService.EsNotaValida(7.5m));
        }

        [Fact]
        public void CalcularPromedio_NotasValidas_Ok()
        {
            var promedio = NotaService.CalcularPromedio(new[] { 5.0m, 6.0m, 4.5m });
            Assert.Equal(5.17m, promedio);
        }

        // (Opcionales, fortalecen la entrega)
        [Fact]
        public void CalcularPromedio_ListadoVacio_LanzaArgumentException()
        {
            Assert.Throws<ArgumentException>(() => NotaService.CalcularPromedio(Array.Empty<decimal>()));
        }

        [Fact]
        public void CalcularPromedio_NotaInvalidaEnLaLista_LanzaArgumentException()
        {
            Assert.Throws<ArgumentException>(() => NotaService.CalcularPromedio(new[] { 6.0m, 8.0m }));
        }
    }
}

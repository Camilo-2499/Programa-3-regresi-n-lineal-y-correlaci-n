using Programa3.RegresionLineal.Dominio;
using Programa3.RegresionLineal.Infraestructura;

namespace Programa3.RegresionLineal.Tests;

/// <summary>
/// Pruebas oficiales del SEI (Software Engineering Institute) para el Programa 3.
/// Valida que BetaCero, BetaUno, CoeficienteR, RCuadrado y Yk coincidan con la Tabla 2 dentro de la tolerancia de +-0.01 o +-0.001 según los decimales oficiales de la tabla.
/// </summary>
public class RegresionLinealOficialTests
{
    private const double XkPrediccion = 386.0;

    [Fact]
    public void Test1_ProxyVsActualLOC_CalculaParametrosCorrectos()
    {
        // Arrange - Datos de la Tabla 1 del SEI: Estimated Proxy Size (X) vs Actual Added/Modified LOC (Y)
        var pares = new ListaEnlazadaPares
        {
            (130, 186),
            (650, 699),
            (99, 132),
            (150, 272),
            (128, 291),
            (302, 331),
            (95, 199),
            (945, 1890),
            (368, 788),
            (961, 1601)
        };

        // Act
        var res = CalculadoraRegresion.Calcular(pares, XkPrediccion);

        // Assert - Valores esperados según Tabla 2 del SEI:
        // BetaCero = -22.55, BetaUno = 1.7279, r = 0.9545, r^2 = 0.9111, y_k = 644.429
        Assert.Equal(10, res.N);
        Assert.Equal(-22.55, Math.Round(res.BetaCero, 2));
        Assert.Equal(1.7279, Math.Round(res.BetaUno, 4));
        Assert.Equal(0.9545, Math.Round(res.CoeficienteR, 4));
        Assert.Equal(0.9111, Math.Round(res.RCuadrado, 4));
        Assert.Equal(644.429, Math.Round(res.Yk, 3));
    }

    [Fact]
    public void Test2_ProxyVsActualHours_CalculaParametrosCorrectos()
    {
        // Arrange - Datos de la Tabla 1 del SEI: Estimated Proxy Size (X) vs Actual Development Hours (Y)
        var pares = new ListaEnlazadaPares
        {
            (130, 15.0),
            (650, 69.9),
            (99, 6.5),
            (150, 22.4),
            (128, 28.4),
            (302, 65.9),
            (95, 19.4),
            (945, 198.7),
            (368, 38.8),
            (961, 138.2)
        };

        // Act
        var res = CalculadoraRegresion.Calcular(pares, XkPrediccion);

        // Assert - Valores esperados según Tabla 2 del SEI:
        // BetaCero = -4.039, BetaUno = 0.1681, r = 0.9333, r^2 = 0.8711, y_k = 60.858
        Assert.Equal(10, res.N);
        Assert.Equal(-4.039, Math.Round(res.BetaCero, 3));
        Assert.Equal(0.1681, Math.Round(res.BetaUno, 4));
        Assert.Equal(0.9333, Math.Round(res.CoeficienteR, 4));
        Assert.Equal(0.8711, Math.Round(res.RCuadrado, 4));
        Assert.Equal(60.858, Math.Round(res.Yk, 3));
    }

    [Fact]
    public void Test3_PlanVsActualLOC_CalculaParametrosCorrectos()
    {
        // Arrange - Datos de la Tabla 1 del SEI: Planned Added/Modified LOC (X) vs Actual Added/Modified LOC (Y)
        var pares = new ListaEnlazadaPares
        {
            (163, 186),
            (765, 699),
            (141, 132),
            (166, 272),
            (137, 291),
            (355, 331),
            (136, 199),
            (1206, 1890),
            (433, 788),
            (1130, 1601)
        };

        // Act
        var res = CalculadoraRegresion.Calcular(pares, XkPrediccion);

        // Assert - Valores esperados según Tabla 2 del SEI:
        // BetaCero = -23.92, BetaUno = 1.43097, r = 0.9631, r^2 = 0.9276, y_k = 528.4294
        Assert.Equal(10, res.N);
        Assert.Equal(-23.92, Math.Round(res.BetaCero, 2));
        Assert.Equal(1.43097, Math.Round(res.BetaUno, 5));
        Assert.Equal(0.9631, Math.Round(res.CoeficienteR, 4));
        Assert.Equal(0.9276, Math.Round(res.RCuadrado, 4));
        Assert.Equal(528.429, Math.Round(res.Yk, 3));
    }

    [Fact]
    public void Test4_PlanVsActualHours_CalculaParametrosCorrectos()
    {
        // Arrange - Datos de la Tabla 1 del SEI: Planned Added/Modified LOC (X) vs Actual Development Hours (Y)
        var pares = new ListaEnlazadaPares
        {
            (163, 15.0),
            (765, 69.9),
            (141, 6.5),
            (166, 22.4),
            (137, 28.4),
            (355, 65.9),
            (136, 19.4),
            (1206, 198.7),
            (433, 38.8),
            (1130, 138.2)
        };

        // Act
        var res = CalculadoraRegresion.Calcular(pares, XkPrediccion);

        // Assert - Valores esperados según Tabla 2 del SEI:
        // BetaCero = -4.604, BetaUno = 0.140164, r = 0.9480, r^2 = 0.8988, y_k = 49.4994
        Assert.Equal(10, res.N);
        Assert.Equal(-4.604, Math.Round(res.BetaCero, 3));
        Assert.Equal(0.140164, Math.Round(res.BetaUno, 6));
        Assert.Equal(0.9480, Math.Round(res.CoeficienteR, 4));
        Assert.Equal(0.8988, Math.Round(res.RCuadrado, 4));
        Assert.Equal(49.499, Math.Round(res.Yk, 3));
    }

    [Theory]
    [InlineData("datos/test1_proxy_vs_actual_loc.txt", -22.55, 1.7279, 0.9545, 0.9111, 644.429)]
    [InlineData("datos/test2_proxy_vs_actual_hours.txt", -4.039, 0.1681, 0.9333, 0.8711, 60.858)]
    [InlineData("datos/test3_plan_vs_actual_loc.txt", -23.92, 1.43097, 0.9631, 0.9276, 528.429)]
    [InlineData("datos/test4_plan_vs_actual_hours.txt", -4.604, 0.140164, 0.9480, 0.8988, 49.499)]
    public void ArchivosDePrueba_CarganYCalculanCorrectamente(string rutaRelativa, double b0, double b1, double r, double r2, double yk)
    {
        // Encontrar ruta absoluta respecto al directorio raíz de la solución
        string rutaBase = AppContext.BaseDirectory;
        string rutaArchivo = Path.Combine(rutaBase, "..", "..", "..", "..", "..", rutaRelativa);
        rutaArchivo = Path.GetFullPath(rutaArchivo);

        if (!File.Exists(rutaArchivo))
        {
            // Fallback si corre desde otra ubicación
            rutaArchivo = Path.GetFullPath(rutaRelativa);
        }

        Assert.True(File.Exists(rutaArchivo), $"El archivo de prueba no existe: {rutaArchivo}");

        var pares = LectorArchivoPares.Leer(rutaArchivo);
        var res = CalculadoraRegresion.Calcular(pares, XkPrediccion);

        Assert.Equal(10, res.N);
        Assert.InRange(res.BetaCero, b0 - 0.05, b0 + 0.05);
        Assert.InRange(res.BetaUno, b1 - 0.001, b1 + 0.001);
        Assert.InRange(res.CoeficienteR, r - 0.001, r + 0.001);
        Assert.InRange(res.RCuadrado, r2 - 0.001, r2 + 0.001);
        Assert.InRange(res.Yk, yk - 0.05, yk + 0.05);
    }
}

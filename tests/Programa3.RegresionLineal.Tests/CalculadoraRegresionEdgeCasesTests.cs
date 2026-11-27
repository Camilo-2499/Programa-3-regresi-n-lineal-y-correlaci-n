using Programa3.RegresionLineal.Dominio;
using Programa3.RegresionLineal.Infraestructura;

namespace Programa3.RegresionLineal.Tests;

public class CalculadoraRegresionEdgeCasesTests
{
    [Fact]
    public void Calcular_ListaConMenosDe3Elementos_LanzaDatosInvalidosException()
    {
        var lista = new ListaEnlazadaPares
        {
            (10, 20),
            (20, 30)
        };

        var ex = Assert.Throws<DatosInvalidosException>(() =>
            CalculadoraRegresion.Calcular(lista, 50));

        Assert.Contains("Se requieren al menos 3 pares de datos", ex.Message);
    }

    [Fact]
    public void Calcular_TodosLosXIguales_VarianzaCeroEnX_LanzaDatosInvalidosException()
    {
        // Todos los X valen 5 => sum x^2 - n * avgX^2 = 0
        var lista = new ListaEnlazadaPares
        {
            (5, 10),
            (5, 20),
            (5, 30),
            (5, 40)
        };

        var ex = Assert.Throws<DatosInvalidosException>(() =>
            CalculadoraRegresion.Calcular(lista, 50));

        Assert.Contains("varianza de X es cero", ex.Message);
    }

    [Fact]
    public void Calcular_TodosLosYIguales_VarianzaCeroEnY_LanzaDatosInvalidosException()
    {
        // Todos los Y valen 10 => sum y^2 - n * avgY^2 = 0
        var lista = new ListaEnlazadaPares
        {
            (1, 10),
            (2, 10),
            (3, 10),
            (4, 10)
        };

        var ex = Assert.Throws<DatosInvalidosException>(() =>
            CalculadoraRegresion.Calcular(lista, 50));

        Assert.Contains("varianza nula", ex.Message);
    }

    [Fact]
    public void Calcular_PuntosPerfectamenteColineales_RDebeSerUno()
    {
        // y = 2x + 1
        var lista = new ListaEnlazadaPares
        {
            (1, 3),
            (2, 5),
            (3, 7),
            (4, 9),
            (5, 11)
        };

        var res = CalculadoraRegresion.Calcular(lista, 10);

        Assert.InRange(res.BetaCero, 1.0 - 0.0001, 1.0 + 0.0001);
        Assert.InRange(res.BetaUno, 2.0 - 0.0001, 2.0 + 0.0001);
        Assert.InRange(res.CoeficienteR, 1.0 - 0.0001, 1.0 + 0.0001);
        Assert.InRange(res.RCuadrado, 1.0 - 0.0001, 1.0 + 0.0001);
        Assert.InRange(res.Yk, 21.0 - 0.0001, 21.0 + 0.0001); // 2(10) + 1 = 21
    }
}

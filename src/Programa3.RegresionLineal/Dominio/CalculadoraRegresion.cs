using Programa3.RegresionLineal.Infraestructura;

namespace Programa3.RegresionLineal.Dominio;

/// <summary>
/// Motor de cálculo estadístico para regresión lineal simple y correlación de Pearson.
/// </summary>
public static class CalculadoraRegresion
{
    private const int MinimoParesRequeridos = 3;
    private const double ToleranciaCero = 1e-12;

    /// <summary>
    /// Calcula los parámetros de regresión (b0, b1), correlación (r, r^2) y predicción (yk)
    /// a partir de los datos enlazados y una estimación de entrada xk.
    /// </summary>
    /// <param name="datos">Lista enlazada con los pares de datos numéricos (x, y).</param>
    /// <param name="xk">Valor proxy de entrada para la predicción.</param>
    /// <returns>Resultado inmutable con las métricas calculadas.</returns>
    public static ResultadoRegresion Calcular(ListaEnlazadaPares datos, double xk)
    {
        ArgumentNullException.ThrowIfNull(datos);
        ValidarCantidadMinima(datos.Cantidad);

        var (sumaX, sumaY, sumaX2, sumaY2, sumaXY) = AcumularSumatorias(datos);

        int n = datos.Cantidad;
        double mediaX = sumaX / n;
        double mediaY = sumaY / n;

        double betaUno = CalcularBetaUno(n, mediaX, mediaY, sumaX2, sumaXY);
        double betaCero = mediaY - (betaUno * mediaX);

        var (r, rCuadrado) = CalcularCorrelacion(n, sumaX, sumaY, sumaX2, sumaY2, sumaXY);
        double yk = betaCero + (betaUno * xk);

        return new ResultadoRegresion(n, betaCero, betaUno, r, rCuadrado, xk, yk);
    }

    private static void ValidarCantidadMinima(int cantidad)
    {
        if (cantidad < MinimoParesRequeridos)
        {
            throw new DatosInvalidosException(
                $"Se requieren al menos {MinimoParesRequeridos} pares de datos para calcular una regresión representativa. Datos provistos: {cantidad}.");
        }
    }

    private static (double SumaX, double SumaY, double SumaX2, double SumaY2, double SumaXY) AcumularSumatorias(
        ListaEnlazadaPares datos)
    {
        double sumaX = 0, sumaY = 0, sumaX2 = 0, sumaY2 = 0, sumaXY = 0;

        foreach (var (x, y) in datos)
        {
            sumaX += x;
            sumaY += y;
            sumaX2 += x * x;
            sumaY2 += y * y;
            sumaXY += x * y;
        }

        return (sumaX, sumaY, sumaX2, sumaY2, sumaXY);
    }

    private static double CalcularBetaUno(int n, double mediaX, double mediaY, double sumaX2, double sumaXY)
    {
        double denominador = sumaX2 - (n * mediaX * mediaX);

        if (Math.Abs(denominador) < ToleranciaCero)
        {
            throw new DatosInvalidosException(
                "La varianza de X es cero (todos los valores de X son idénticos). No se puede ajustar una recta de regresión.");
        }

        double numerador = sumaXY - (n * mediaX * mediaY);
        return numerador / denominador;
    }

    private static (double R, double RCuadrado) CalcularCorrelacion(
        int n, double sumaX, double sumaY, double sumaX2, double sumaY2, double sumaXY)
    {
        double numerador = (n * sumaXY) - (sumaX * sumaY);
        double factorX = (n * sumaX2) - (sumaX * sumaX);
        double factorY = (n * sumaY2) - (sumaY * sumaY);

        if (factorX <= ToleranciaCero || factorY <= ToleranciaCero)
        {
            throw new DatosInvalidosException(
                "No es posible calcular la correlación (varianza nula en X o Y).");
        }

        double productoFactores = factorX * factorY;
        double r = numerador / Math.Sqrt(productoFactores);
        double rCuadrado = r * r;

        return (r, rCuadrado);
    }
}

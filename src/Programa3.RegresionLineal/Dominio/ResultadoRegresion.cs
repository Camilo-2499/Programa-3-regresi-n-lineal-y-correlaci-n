namespace Programa3.RegresionLineal.Dominio;

/// <summary>
/// Modelo inmutable que contiene el resultado consolidado del análisis de regresión y correlación.
/// </summary>
/// <param name="N">Número de pares de datos procesados.</param>
/// <param name="BetaCero">Intersección de la recta de regresión (b0).</param>
/// <param name="BetaUno">Pendiente de la recta de regresión (b1).</param>
/// <param name="CoeficienteR">Coeficiente de correlación de Pearson (r_xy).</param>
/// <param name="RCuadrado">Coeficiente de determinación (r^2).</param>
/// <param name="Xk">Estimación proxy de entrada.</param>
/// <param name="Yk">Predicción estimada calculada (yk = b0 + b1 * xk).</param>
public sealed record ResultadoRegresion(
    int N,
    double BetaCero,
    double BetaUno,
    double CoeficienteR,
    double RCuadrado,
    double Xk,
    double Yk);

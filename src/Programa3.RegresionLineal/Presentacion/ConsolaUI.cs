using System.Globalization;
using Programa3.RegresionLineal.Dominio;

namespace Programa3.RegresionLineal.Presentacion;

/// <summary>
/// Gestiona la interacción con la consola y el renderizado formal de resultados estadísticos.
/// </summary>
public sealed class ConsolaUI
{
    private readonly TextReader _entrada;
    private readonly TextWriter _salida;

    public ConsolaUI(TextReader entrada, TextWriter salida)
    {
        _entrada = entrada ?? throw new ArgumentNullException(nameof(entrada));
        _salida = salida ?? throw new ArgumentNullException(nameof(salida));
    }

    /// <summary>
    /// Muestra el encabezado del programa.
    /// </summary>
    public void MostrarEncabezado()
    {
        _salida.WriteLine("================================================================================");
        _salida.WriteLine("         PSP1 · PROGRAMA 3 — REGRESIÓN LINEAL Y CORRELACIÓN (SEI)");
        _salida.WriteLine("================================================================================");
    }

    /// <summary>
    /// Solicita al usuario la ruta del archivo de datos.
    /// </summary>
    public string PedirRuta()
    {
        _salida.Write("Ingrese la ruta del archivo con pares de datos (x, y): ");
        string? linea = _entrada.ReadLine();
        return linea?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Solicita el valor proxy de estimación xk, utilizando 386.0 por defecto.
    /// </summary>
    public double PedirXk(double valorPorDefecto = 386.0)
    {
        _salida.Write($"Ingrese la estimación proxy xk [predeterminado {valorPorDefecto.ToString("F1", CultureInfo.InvariantCulture)}]: ");
        string? linea = _entrada.ReadLine();

        if (string.IsNullOrWhiteSpace(linea))
        {
            return valorPorDefecto;
        }

        if (double.TryParse(linea.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double xk))
        {
            return xk;
        }

        _salida.WriteLine($"Valor no válido. Se usará el valor predeterminado {valorPorDefecto.ToString("F1", CultureInfo.InvariantCulture)}.");
        return valorPorDefecto;
    }

    /// <summary>
    /// Imprime la tabla formateada con las métricas calculadas.
    /// </summary>
    public void MostrarResultados(string ruta, ResultadoRegresion resultado)
    {
        ArgumentNullException.ThrowIfNull(resultado);

        _salida.WriteLine();
        _salida.WriteLine($"Ruta analizada : {ruta}");
        _salida.WriteLine($"Pares de datos : {resultado.N}");
        _salida.WriteLine($"Estimación xk  : {resultado.Xk.ToString("F4", CultureInfo.InvariantCulture)}");
        _salida.WriteLine();
        _salida.WriteLine("MÉTRICAS CALCULADAS:");
        _salida.WriteLine(new string('-', 80));
        _salida.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,-28} : {1,14:F4} (completo: {1})", "Parámetro Beta 0 (b0)", resultado.BetaCero));
        _salida.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,-28} : {1,14:F6} (completo: {1})", "Parámetro Beta 1 (b1)", resultado.BetaUno));
        _salida.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,-28} : {1,14:F6} (completo: {1})", "Coeficiente r (r_xy)", resultado.CoeficienteR));
        _salida.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,-28} : {1,14:F6} (completo: {1})", "Coeficiente r^2 (r^2)", resultado.RCuadrado));
        _salida.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0,-28} : {1,14:F4} (completo: {1})", $"Predicción yk (xk={resultado.Xk})", resultado.Yk));
        _salida.WriteLine("================================================================================");
    }

    /// <summary>
    /// Muestra un mensaje de error legible.
    /// </summary>
    public void MostrarError(string mensaje)
    {
        _salida.WriteLine();
        _salida.WriteLine($"ERROR: {mensaje}");
    }
}

using System.Globalization;
using Programa3.RegresionLineal.Dominio;
using Programa3.RegresionLineal.Infraestructura;
using Programa3.RegresionLineal.Presentacion;

namespace Programa3.RegresionLineal;

/// <summary>
/// Orquestador del flujo principal: lectura, cálculo estadístico y presentación.
/// </summary>
public static class Aplicacion
{
    private const double XkPredeterminado = 386.0;

    /// <summary>
    /// Ejecuta el flujo principal del Programa 3.
    /// </summary>
    /// <param name="args">Argumentos de consola: [ruta_archivo] [opcional_xk].</param>
    /// <param name="entrada">Lector de entrada.</param>
    /// <param name="salida">Escritor de salida.</param>
    /// <returns>0 si la ejecución fue exitosa; 1 si ocurrió un error controlado.</returns>
    public static int Ejecutar(string[] args, TextReader entrada, TextWriter salida)
    {
        var ui = new ConsolaUI(entrada, salida);
        ui.MostrarEncabezado();

        string ruta = args.Length > 0 ? args[0] : ui.PedirRuta();
        double xk = ObtenerXk(args, ui);

        try
        {
            var datos = LectorArchivoPares.Leer(ruta);
            var resultado = CalculadoraRegresion.Calcular(datos, xk);

            ui.MostrarResultados(ruta, resultado);
            return 0;
        }
        catch (DatosInvalidosException ex)
        {
            ui.MostrarError(ex.Message);
            return 1;
        }
    }

    private static double ObtenerXk(string[] args, ConsolaUI ui)
    {
        if (args.Length > 1 &&
            double.TryParse(args[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double xkArg))
        {
            return xkArg;
        }

        if (args.Length > 0)
        {
            return XkPredeterminado;
        }

        return ui.PedirXk(XkPredeterminado);
    }
}

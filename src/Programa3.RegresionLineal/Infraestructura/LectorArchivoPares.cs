using System.Globalization;
using System.Text;
using Programa3.RegresionLineal.Dominio;

namespace Programa3.RegresionLineal.Infraestructura;

/// <summary>
/// Lee y procesa archivos de texto con pares de datos numéricos (X, Y).
/// </summary>
public static class LectorArchivoPares
{
    private static readonly char[] Delimitadores = [',', ';', '\t', ' '];

    /// <summary>
    /// Lee un archivo de texto y devuelve los pares de datos en una lista enlazada.
    /// </summary>
    /// <param name="ruta">Ruta al archivo de datos.</param>
    /// <returns>Instancia de <see cref="ListaEnlazadaPares"/> con los datos leídos.</returns>
    /// <exception cref="DatosInvalidosException">Se lanza si la ruta es inválida o el formato no es numérico.</exception>
    public static ListaEnlazadaPares Leer(string ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta))
        {
            throw new DatosInvalidosException("Debe proporcionar una ruta de archivo de datos válida.");
        }

        string rutaLimpia = ruta.Trim('\"', '\'');

        if (!File.Exists(rutaLimpia))
        {
            throw new DatosInvalidosException($"No se encontró el archivo de datos «{rutaLimpia}». Verifique la ruta.");
        }

        string[] lineas = LeerLineasArchivo(rutaLimpia);
        return ProcesarLineas(lineas, Path.GetFileName(rutaLimpia));
    }

    private static string[] LeerLineasArchivo(string ruta)
    {
        try
        {
            return File.ReadAllLines(ruta, Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DatosInvalidosException($"Error de acceso al leer «{Path.GetFileName(ruta)}»: {ex.Message}", ex);
        }
    }

    private static ListaEnlazadaPares ProcesarLineas(string[] lineas, string nombreArchivo)
    {
        var lista = new ListaEnlazadaPares();
        int numeroLinea = 0;

        foreach (string linea in lineas)
        {
            numeroLinea++;
            string lineaLimpia = linea.Trim();

            int idxComentarioSlash = lineaLimpia.IndexOf("//", StringComparison.Ordinal);
            if (idxComentarioSlash >= 0)
            {
                lineaLimpia = lineaLimpia[..idxComentarioSlash].Trim();
            }

            int idxComentarioHash = lineaLimpia.IndexOf('#');
            if (idxComentarioHash >= 0)
            {
                lineaLimpia = lineaLimpia[..idxComentarioHash].Trim();
            }

            if (string.IsNullOrWhiteSpace(lineaLimpia))
            {
                continue;
            }

            var partes = lineaLimpia.Split(Delimitadores, StringSplitOptions.RemoveEmptyEntries);

            if (partes.Length < 2)
            {
                throw new DatosInvalidosException(
                    $"Archivo «{nombreArchivo}», línea {numeroLinea}: se esperaban 2 valores numéricos (X, Y), pero se encontró: «{lineaLimpia}».");
            }

            double x = ParsearNumero(partes[0], numeroLinea, "X", nombreArchivo);
            double y = ParsearNumero(partes[1], numeroLinea, "Y", nombreArchivo);

            lista.Agregar(x, y);
        }

        if (lista.Cantidad == 0)
        {
            throw new DatosInvalidosException($"El archivo «{nombreArchivo}» no contiene datos numéricos procesables.");
        }

        return lista;
    }

    private static double ParsearNumero(string texto, int linea, string variable, string archivo)
    {
        if (double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor) &&
            !double.IsInfinity(valor) && !double.IsNaN(valor))
        {
            return valor;
        }

        throw new DatosInvalidosException(
            $"Archivo «{archivo}», línea {linea}: el valor «{texto}» para {variable} no es un número real válido. Use punto decimal (ej. 15.0).");
    }
}

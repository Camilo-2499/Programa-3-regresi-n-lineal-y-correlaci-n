using System.Globalization;
using Programa3.RegresionLineal.Dominio;
using Programa3.RegresionLineal.Presentacion;

namespace Programa3.RegresionLineal.Tests;

public class AplicacionTests
{
    [Fact]
    public void Ejecutar_ConArgumentosValidos_RetornaCeroYImprimeResultados()
    {
        string rutaBase = AppContext.BaseDirectory;
        string rutaArchivo = Path.Combine(rutaBase, "..", "..", "..", "..", "..", "datos", "test1_proxy_vs_actual_loc.txt");
        rutaArchivo = Path.GetFullPath(rutaArchivo);

        if (!File.Exists(rutaArchivo))
        {
            rutaArchivo = Path.GetFullPath("datos/test1_proxy_vs_actual_loc.txt");
        }

        var salida = new StringWriter();
        var entrada = new StringReader(string.Empty);

        int codigo = Aplicacion.Ejecutar([rutaArchivo, "386"], entrada, salida);

        Assert.Equal(0, codigo);
        string texto = salida.ToString();
        Assert.Contains("MÉTRICAS CALCULADAS", texto);
        Assert.Contains("Beta 0", texto);
        Assert.Contains("Beta 1", texto);
        Assert.Contains("644.429", texto);
    }

    [Fact]
    public void Ejecutar_ConFlagXk_RetornaCeroYParseaCorrectamente()
    {
        string rutaBase = AppContext.BaseDirectory;
        string rutaArchivo = Path.Combine(rutaBase, "..", "..", "..", "..", "..", "datos", "test2_proxy_vs_actual_hours.txt");
        rutaArchivo = Path.GetFullPath(rutaArchivo);

        if (!File.Exists(rutaArchivo))
        {
            rutaArchivo = Path.GetFullPath("datos/test2_proxy_vs_actual_hours.txt");
        }

        var salida = new StringWriter();
        var entrada = new StringReader(string.Empty);

        int codigo = Aplicacion.Ejecutar(["--xk", "386", rutaArchivo], entrada, salida);

        Assert.Equal(0, codigo);
        string texto = salida.ToString();
        Assert.Contains("60.858", texto);
    }

    [Fact]
    public void Ejecutar_ArchivoInexistente_RetornaUnoYMuestraError()
    {
        var salida = new StringWriter();
        var entrada = new StringReader(string.Empty);

        int codigo = Aplicacion.Ejecutar(["archivo_falso_que_no_existe.txt"], entrada, salida);

        Assert.Equal(1, codigo);
        string texto = salida.ToString();
        Assert.Contains("ERROR:", texto);
        Assert.Contains("No se encontró el archivo", texto);
    }

    [Fact]
    public void ConsolaUI_PedirXk_TextoInvalido_UsaValorPorDefecto()
    {
        var entrada = new StringReader("texto_no_valido\n");
        var salida = new StringWriter();
        var ui = new ConsolaUI(entrada, salida);

        double xk = ui.PedirXk(386.0);

        Assert.Equal(386.0, xk);
        Assert.Contains("Valor no válido. Se usará el valor predeterminado", salida.ToString());
    }

    [Fact]
    public void ConsolaUI_PedirXk_LineaVacia_UsaValorPorDefecto()
    {
        var entrada = new StringReader("\n");
        var salida = new StringWriter();
        var ui = new ConsolaUI(entrada, salida);

        double xk = ui.PedirXk(500.0);

        Assert.Equal(500.0, xk);
    }

    [Fact]
    public void ConsolaUI_PedirRuta_LeeCorrectamente()
    {
        var entrada = new StringReader("  mi_ruta.txt  \n");
        var salida = new StringWriter();
        var ui = new ConsolaUI(entrada, salida);

        string ruta = ui.PedirRuta();

        Assert.Equal("mi_ruta.txt", ruta);
    }
}

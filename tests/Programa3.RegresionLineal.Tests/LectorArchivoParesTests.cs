using Programa3.RegresionLineal.Infraestructura;

namespace Programa3.RegresionLineal.Tests;

public class LectorArchivoParesTests : IDisposable
{
    private readonly string _archivoTemp;

    public LectorArchivoParesTests()
    {
        _archivoTemp = Path.GetTempFileName();
    }

    public void Dispose()
    {
        if (File.Exists(_archivoTemp))
        {
            File.Delete(_archivoTemp);
        }
    }

    [Fact]
    public void Leer_ConComasYEspacios_LeeCorrectamente()
    {
        File.WriteAllLines(_archivoTemp, new[]
        {
            "130, 186",
            "650, 699",
            "99, 132"
        });

        var lista = LectorArchivoPares.Leer(_archivoTemp);

        Assert.Equal(3, lista.Cantidad);
        var elementos = lista.ToArray();
        Assert.Equal(130, elementos[0].X);
        Assert.Equal(186, elementos[0].Y);
    }

    [Fact]
    public void Leer_ConComentariosYLineasVacias_IgnoraComentarios()
    {
        File.WriteAllLines(_archivoTemp, new[]
        {
            "# Este es un comentario de cabecera",
            "// Otro comentario",
            "",
            "10.5 20.5 # comentario inline",
            "30.0 \t 40.0 // comentario slash",
            "   ",
            "50.25, 60.75"
        });

        var lista = LectorArchivoPares.Leer(_archivoTemp);

        Assert.Equal(3, lista.Cantidad);
        var elementos = lista.ToArray();
        Assert.Equal(10.5, elementos[0].X);
        Assert.Equal(20.5, elementos[0].Y);
        Assert.Equal(30.0, elementos[1].X);
        Assert.Equal(40.0, elementos[1].Y);
        Assert.Equal(50.25, elementos[2].X);
        Assert.Equal(60.75, elementos[2].Y);
    }

    [Fact]
    public void Leer_ArchivoNoExiste_LanzaDatosInvalidosException()
    {
        var ex = Assert.Throws<DatosInvalidosException>(() =>
            LectorArchivoPares.Leer("archivo_que_no_existe_12345.txt"));

        Assert.Contains("No se encontró el archivo", ex.Message);
    }

    [Fact]
    public void Leer_RutaVaciaONula_LanzaDatosInvalidosException()
    {
        Assert.Throws<DatosInvalidosException>(() => LectorArchivoPares.Leer("   "));
    }

    [Fact]
    public void Leer_LineaConMenosDeDosColumnas_LanzaDatosInvalidosException()
    {
        File.WriteAllLines(_archivoTemp, new[]
        {
            "130, 186",
            "solo_un_numero_100"
        });

        var ex = Assert.Throws<DatosInvalidosException>(() =>
            LectorArchivoPares.Leer(_archivoTemp));

        Assert.Contains("línea 2", ex.Message);
        Assert.Contains("se esperaban 2 valores numéricos", ex.Message);
    }

    [Fact]
    public void Leer_LineaConValoresNoNumericos_LanzaDatosInvalidosException()
    {
        File.WriteAllLines(_archivoTemp, new[]
        {
            "130, 186",
            "texto, no_es_numero"
        });

        var ex = Assert.Throws<DatosInvalidosException>(() =>
            LectorArchivoPares.Leer(_archivoTemp));

        Assert.Contains("línea 2", ex.Message);
        Assert.Contains("no es un número real válido", ex.Message);
    }
}

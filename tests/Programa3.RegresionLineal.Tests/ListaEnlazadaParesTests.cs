using Programa3.RegresionLineal.Dominio;

namespace Programa3.RegresionLineal.Tests;

public class ListaEnlazadaParesTests
{
    [Fact]
    public void ListaNueva_IniciaVacia_ConCantidadCero()
    {
        var lista = new ListaEnlazadaPares();

        Assert.True(lista.EstaVacia);
        Assert.Equal(0, lista.Cantidad);
        Assert.Empty(lista);
    }

    [Fact]
    public void Agregar_UnElemento_ActualizaPropiedades()
    {
        var lista = new ListaEnlazadaPares();

        lista.Agregar(10.5, 20.75);

        Assert.False(lista.EstaVacia);
        Assert.Equal(1, lista.Cantidad);
        var primer = lista.First();
        Assert.Equal(10.5, primer.X);
        Assert.Equal(20.75, primer.Y);
    }

    [Fact]
    public void Agregar_MultiplesElementos_PreservaOrdenFIFO()
    {
        var lista = new ListaEnlazadaPares
        {
            (1.0, 2.0),
            (3.0, 4.0),
            (5.0, 6.0)
        };

        Assert.Equal(3, lista.Cantidad);
        var array = lista.ToArray();
        Assert.Equal((1.0, 2.0), array[0]);
        Assert.Equal((3.0, 4.0), array[1]);
        Assert.Equal((5.0, 6.0), array[2]);
    }

    [Fact]
    public void Vaciar_DejaListaVacia()
    {
        var lista = new ListaEnlazadaPares { (1, 2), (3, 4) };
        Assert.Equal(2, lista.Cantidad);

        lista.Vaciar();

        Assert.True(lista.EstaVacia);
        Assert.Equal(0, lista.Cantidad);
        Assert.Empty(lista);
    }

    [Fact]
    public void Iteracion_ConForeach_RecorreTodosLosElementos()
    {
        var lista = new ListaEnlazadaPares { (10, 20), (30, 40) };
        double sumaX = 0;
        double sumaY = 0;

        foreach (var (x, y) in lista)
        {
            sumaX += x;
            sumaY += y;
        }

        Assert.Equal(40, sumaX);
        Assert.Equal(60, sumaY);
    }
}

using System.Collections;

namespace Programa3.RegresionLineal.Dominio;

/// <summary>
/// Colección lineal enlazada propia optimizada para almacenar pares de datos numéricos (X, Y).
/// Evolución directa de la clase ListaEnlazada del Programa 1.
/// </summary>
public sealed class ListaEnlazadaPares : IEnumerable<(double X, double Y)>
{
    private NodoPar? _primero;
    private NodoPar? _ultimo;

    /// <summary>
    /// Cantidad de pares de datos almacenados en la lista (n).
    /// </summary>
    public int Cantidad { get; private set; }

    /// <summary>
    /// Agrega un nuevo par de datos (X, Y) al final de la lista en O(1).
    /// </summary>
    /// <param name="x">Valor real X.</param>
    /// <param name="y">Valor real Y.</param>
    public void Agregar(double x, double y)
    {
        var nuevo = new NodoPar(x, y);

        if (_ultimo is null)
        {
            _primero = nuevo;
        }
        else
        {
            _ultimo.Siguiente = nuevo;
        }

        _ultimo = nuevo;
        Cantidad++;
    }

    /// <summary>
    /// Retorna un enumerador que itera a través de los pares de datos almacenados.
    /// </summary>
    public IEnumerator<(double X, double Y)> GetEnumerator()
    {
        var actual = _primero;
        while (actual is not null)
        {
            yield return (actual.X, actual.Y);
            actual = actual.Siguiente;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}

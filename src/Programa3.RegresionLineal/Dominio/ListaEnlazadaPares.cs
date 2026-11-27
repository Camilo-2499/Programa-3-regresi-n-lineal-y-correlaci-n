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
    /// Indica si la lista se encuentra vacía.
    /// </summary>
    public bool EstaVacia => Cantidad == 0;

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
    /// Soporte para inicializadores de colecciones de C# agregando un par (X, Y).
    /// </summary>
    public void Add(double x, double y) => Agregar(x, y);

    /// <summary>
    /// Soporte para inicializadores de colecciones de C# agregando una tupla (X, Y).
    /// </summary>
    public void Add((double X, double Y) par) => Agregar(par.X, par.Y);

    /// <summary>
    /// Limpia todos los nodos de la lista enlazada.
    /// </summary>
    public void Vaciar()
    {
        _primero = null;
        _ultimo = null;
        Cantidad = 0;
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

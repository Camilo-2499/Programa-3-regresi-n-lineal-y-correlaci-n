namespace Programa3.RegresionLineal.Dominio;

/// <summary>
/// Nodo de la lista enlazada que almacena un par de datos reales (X, Y).
/// Evolución de la estructura simple desarrollada en el Programa 1.
/// </summary>
public sealed class NodoPar
{
    /// <summary>
    /// Componente X del par de datos (variable independiente).
    /// </summary>
    public double X { get; }

    /// <summary>
    /// Componente Y del par de datos (variable dependiente).
    /// </summary>
    public double Y { get; }

    /// <summary>
    /// Referencia al siguiente nodo en la secuencia enlazada.
    /// </summary>
    public NodoPar? Siguiente { get; set; }

    /// <summary>
    /// Inicializa una nueva instancia de <see cref="NodoPar"/>.
    /// </summary>
    /// <param name="x">Valor real X.</param>
    /// <param name="y">Valor real Y.</param>
    public NodoPar(double x, double y)
    {
        X = x;
        Y = y;
        Siguiente = null;
    }
}

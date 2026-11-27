namespace Programa3.RegresionLineal.Infraestructura;

/// <summary>
/// Excepción lanzada cuando los datos de entrada son insuficientes, inválidos o matemáticamente inconsistentes.
/// </summary>
public sealed class DatosInvalidosException : Exception
{
    public DatosInvalidosException(string mensaje) : base(mensaje)
    {
    }

    public DatosInvalidosException(string mensaje, Exception innerException) : base(mensaje, innerException)
    {
    }
}

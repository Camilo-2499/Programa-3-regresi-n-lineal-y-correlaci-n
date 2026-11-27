# Diseño · Pseudocódigo de Algoritmos Matemáticos

Proyecto: **Programa 3 — Regresión Lineal y Correlación**  
Nivel: **PSP1 / PSP0.1**

Este documento detalla los algoritmos matemáticos y las estructuras de datos **antes** de codificar en C#.

---

## 1. Estructura de Datos: Lista Enlazada de Pares (`ListaEnlazadaPares`)

```text
CLASE NodoPar
    X : real
    Y : real
    Siguiente : NodoPar o nulo
    
    CONSTRUCTOR(x, y)
        X ← x
        Y ← y
        Siguiente ← nulo
    FIN CONSTRUCTOR
FIN CLASE

CLASE ListaEnlazadaPares
    _primero ← nulo
    _ultimo ← nulo
    Cantidad ← 0

    PROCEDIMIENTO Agregar(x, y)
        nuevo ← nuevo NodoPar(x, y)
        SI _ultimo == nulo ENTONCES
            _primero ← nuevo
        SINO
            _ultimo.Siguiente ← nuevo
        FIN SI
        _ultimo ← nuevo
        Cantidad ← Cantidad + 1
    FIN PROCEDIMIENTO

    ITERADOR Recorrer()
        actual ← _primero
        MIENTRAS actual != nulo HACER
            ENTREGAR (actual.X, actual.Y)
            actual ← actual.Siguiente
        FIN MIENTRAS
    FIN ITERADOR
FIN CLASE
```

---

## 2. Motor Matemático de Regresión (`CalculadoraRegresion.Calcular`)

```text
FUNCIÓN Calcular(datos : ListaEnlazadaPares, xk : real) : ResultadoRegresion
    // 1. Validaciones previas
    n ← datos.Cantidad
    SI n < 3 ENTONCES
        LANZAR DatosInvalidosException("Se requieren al menos 3 pares de datos correlacionados.")
    FIN SI

    // 2. Acumulación de sumatorias en una sola pasada O(n)
    sumaX ← 0.0
    sumaY ← 0.0
    sumaX2 ← 0.0
    sumaY2 ← 0.0
    sumaXY ← 0.0

    PARA CADA (x, y) EN datos.Recorrer() HACER
        sumaX  ← sumaX + x
        sumaY  ← sumaY + y
        sumaX2 ← sumaX2 + (x * x)
        sumaY2 ← sumaY2 + (y * y)
        sumaXY ← sumaXY + (x * y)
    FIN PARA

    // 3. Medias aritméticas
    mediaX ← sumaX / n
    mediaY ← sumaY / n

    // 4. Cálculo de Beta 1 y Beta 0
    // Denominador = sum(x^2) - n * (mediaX)^2
    denominadorBeta1 ← sumaX2 - (n * mediaX * mediaX)
    SI valor_absoluto(denominadorBeta1) < 1e-12 ENTONCES
        LANZAR DatosInvalidosException("La varianza de x es cero (todos los valores de x son idénticos).")
    FIN SI

    numeradorBeta1 ← sumaXY - (n * mediaX * mediaY)
    beta1 ← numeradorBeta1 / denominadorBeta1
    beta0 ← mediaY - (beta1 * mediaX)

    // 5. Cálculo del Coeficiente de Correlación r_xy y r^2
    numeradorR ← (n * sumaXY) - (sumaX * sumaY)
    factorX ← (n * sumaX2) - (sumaX * sumaX)
    factorY ← (n * sumaY2) - (sumaY * sumaY)

    productoFactores ← factorX * factorY
    SI productoFactores <= 0.0 ENTONCES
        LANZAR DatosInvalidosException("No es posible calcular la correlación (varianza nula en x o y).")
    FIN SI

    r ← numeradorR / raiz_cuadrada(productoFactores)
    r2 ← r * r

    // 6. Proyección estimada yk dada la entrada xk
    yk ← beta0 + (beta1 * xk)

    RETORNAR nuevo ResultadoRegresion(n, beta0, beta1, r, r2, xk, yk)
FIN FUNCIÓN
```

---

## 3. Algoritmo del Lector de Archivos (`LectorArchivoPares`)

```text
FUNCIÓN Leer(rutaArchivo : Cadena) : ListaEnlazadaPares
    SI rutaArchivo es Vacía O NO existe_archivo(rutaArchivo) ENTONCES
        LANZAR DatosInvalidosException("No se encontró el archivo de datos especificado.")
    FIN SI

    lista ← nueva ListaEnlazadaPares()
    numeroLinea ← 0

    PARA CADA linea EN leer_lineas(rutaArchivo) HACER
        numeroLinea ← numeroLinea + 1
        lineaLimpia ← QuitarEspaciosExtremos(linea)

        SI lineaLimpia es Vacía ENTONCES
            CONTINUAR
        FIN SI

        // Separar admitiendo comas, punto y coma, tabs o múltiples espacios consecutivos
        partes ← DividirPorDelimitadores(lineaLimpia, [',', ';', '\t', ' '], ignorarVacíos: VERDADERO)
        SI longitud(partes) < 2 ENTONCES
            LANZAR DatosInvalidosException("Línea " + numeroLinea + ": se esperaban 2 valores numéricos (x, y).")
        FIN SI

        x ← ParsearDoubleCulturaInvariante(partes[0])
        y ← ParsearDoubleCulturaInvariante(partes[1])

        lista.Agregar(x, y)
    FIN PARA

    SI lista.Cantidad < 3 ENTONCES
        LANZAR DatosInvalidosException("El archivo debe contener al menos 3 filas de datos numéricos.")
    FIN SI

    RETORNAR lista
FIN FUNCIÓN
```

---

## 4. Prueba de Escritorio Manual (Verificación con Tabla 3 del Kit SEI)

Datos del Ejemplo del SEI ($n = 10, x_k = 386$):

| Variable | Sumatoria Obtenida |
|---|---|
| $n$ | 10 |
| $\sum x$ | 3 828.0 |
| $\sum y$ | 6 389.0 |
| $\bar{x} = 3828 / 10$ | **382.8** |
| $\bar{y} = 6389 / 10$ | **638.9** |
| $\sum x^2$ | 2 540 284.0 |
| $\sum y^2$ | 7 604 693.0 |
| $\sum xy$ | 4 303 108.0 |
| Numerador $\beta_1$ | $4303108 - 10(382.8)(638.9) = \mathbf{1 857 399.2}$ |
| Denominador $\beta_1$ | $2540284 - 10(382.8)^2 = \mathbf{1 074 925.6}$ |
| **$\beta_1$** | $1857399.2 / 1074925.6 = \mathbf{1.727932}$ |
| **$\beta_0$** | $638.9 - (1.727932 \times 382.8) = \mathbf{-22.5525}$ |
| Numerador $r$ | $10(4303108) - (3828)(6389) = 18 573 988.0$ |
| Factor $X$ | $10(2540284) - (3828)^2 = 10 749 256.0$ |
| Factor $Y$ | $10(7604693) - (6389)^2 = 35 227 609.0$ |
| Denominador $r$ | $\sqrt{10749256 \times 35227609} = 19 459 460.18$ |
| **$r_{x,y}$** | $18573988 / 19459460.18 = \mathbf{0.954497}$ |
| **$r^2$** | $(0.954497)^2 = \mathbf{0.911064}$ |
| **$y_k$** ($x_k = 386$) | $-22.5525 + 1.727932(386) = \mathbf{644.4294}$ |

**Conclusión:** La prueba de escritorio manual coincide exactamente con la Tabla 2 del SEI:
* $\beta_0 = -22.55$
* $\beta_1 = 1.7279$
* $r = 0.9545$
* $r^2 = 0.9111$
* $y_k = 644.429$

El diseño matemático está verificado y aprobado.

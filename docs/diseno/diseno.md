# Diseño de Arquitectura y Componentes · Programa 3

Entradas: `docs/planeacion/requisitos.md` (RF-01 a RF-07, RNF-01 a RNF-07).  
Salidas: este documento, `pseudocodigo.md` y `estandar_codificacion.md`.

---

## 1. Arquitectura en 4 Capas

Manteniendo la arquitectura limpia de los Programas 1 y 2:

```
┌────────────────────────────────────────────────────────┐
│                      PRESENTACIÓN                      │
│      (ConsolaUI: entrada de ruta/xk y tabla SEI)       │
└───────────────────────────┬────────────────────────────┘
                            │ usa
┌───────────────────────────▼────────────────────────────┐
│                       APLICACIÓN                       │
│    (Aplicacion.cs: orquestador del flujo del sistema)  │
└───────────────┬────────────────────────────┬───────────┘
                │ coordina                   │ coordina
┌───────────────▼──────────┐      ┌──────────▼───────────┐
│     INFRAESTRUCTURA      │      │       DOMINIO        │
│   (LectorArchivoPares:   │      │ (ListaEnlazadaPares, │
│    lectura y parsing)    │      │  Calculadora,        │
└──────────────────────────┘      │  ResultadoRegresion) │
                                  └──────────────────────┘
```

| Capa | Componente | Responsabilidad | Requisitos |
|---|---|---|---|
| **Presentación** | `Presentacion/ConsolaUI.cs` | Solicitar ruta y estimación $x_k$, mostrar errores claros y renderizar la tabla con $\beta_0, \beta_1, r, r^2, y_k$. | RF-05, RF-06, RNF-02 |
| **Aplicación** | `Aplicacion.cs` | Orquestar el flujo: lectura del archivo $\rightarrow$ cálculo $\rightarrow$ presentación $\rightarrow$ retorno de código de salida. | RF-01 a RF-07 |
| **Infraestructura** | `Infraestructura/LectorArchivoPares.cs` | Lee archivos de texto con dos números reales por línea (separados por coma, tab o espacio) en cultura invariante. | RF-01, RF-07, RNF-02 |
| **Infraestructura** | `Infraestructura/DatosInvalidosException.cs` | Excepción para errores de formato, archivos inexistentes o valores no numéricos. | RF-07 |
| **Dominio** | `Dominio/NodoPar.cs` | Nodo de la lista enlazada que almacena el par de reales `(double X, double Y)`. | RF-02 |
| **Dominio** | `Dominio/ListaEnlazadaPares.cs` | Lista enlazada propia (mejora del Prog 1) con iterador y acumuladores. | RF-02 |
| **Dominio** | `Dominio/ResultadoRegresion.cs` | Record inmutable con los resultados calculados ($n, \beta_0, \beta_1, r, r^2, x_k, y_k$). | RF-03 a RF-05 |
| **Dominio** | `Dominio/CalculadoraRegresion.cs` | Motor matemático: calcula $\sum x, \sum y, \sum x^2, \sum y^2, \sum xy$, medias, $\beta_1, \beta_0, r_{x,y}, r^2$ y proyección $y_k$. | RF-03, RF-04, RF-05, RF-07 |

---

## 2. Diagrama de Clases (Estructura Lógica)

```text
+-------------------------------------------------------------+
|                          NodoPar                            |
+-------------------------------------------------------------+
| + X: double                                                 |
| + Y: double                                                 |
| + Siguiente: NodoPar?                                       |
+-------------------------------------------------------------+

+-------------------------------------------------------------+
|                    ListaEnlazadaPares                       |
+-------------------------------------------------------------+
| - _primero: NodoPar?                                        |
| - _ultimo: NodoPar?                                         |
| + Cantidad: int                                             |
+-------------------------------------------------------------+
| + Agregar(x: double, y: double)                             |
| + Recorrer(): IEnumerable<(double X, double Y)>             |
+-------------------------------------------------------------+

+-------------------------------------------------------------+
|                     ResultadoRegresion                      |
+-------------------------------------------------------------+
| + N: int                                                    |
| + BetaCero: double                                          |
| + BetaUno: double                                           |
| + CoeficienteR: double                                      |
| + RCuadrado: double                                         |
| + Xk: double                                                |
| + Yk: double                                                |
+-------------------------------------------------------------+

+-------------------------------------------------------------+
|                    CalculadoraRegresion                     |
+-------------------------------------------------------------+
| + Calcular(datos: ListaEnlazadaPares, xk: double): ResultadoRegresion |
| - CalcularSumatorias(...)                                   |
| - CalcularBetaUno(...) : double                             |
| - CalcularBetaCero(...) : double                            |
| - CalcularCorrelacion(...) : (double R, double R2)          |
| - CalcularPrediccion(...) : double                          |
+-------------------------------------------------------------+
```

---

## 3. Formato de Salida en Pantalla (Diseño de Interfaz)

```text
================================================================================
       PSP1 · PROGRAMA 3 — REGRESIÓN LINEAL Y CORRELACIÓN (SEI)
================================================================================
Ruta analizada : datos/test1_proxy_vs_actual_loc.txt
Pares de datos : 10
Estimación xk  : 386.0000

MÉTRICAS CALCULADAS:
--------------------------------------------------------------------------------
Parámetro Beta 0 (b0)       : -22.5525
Parámetro Beta 1 (b1)       : 1.727932
Coeficiente r (r_xy)        : 0.954497
Coeficiente r^2 (r^2)       : 0.911064
Predicción yk (para xk=386) : 644.4294
================================================================================
```

---

## 4. Trazabilidad Requisito → Diseño → Caso de Prueba

| Requisito | Componente de Diseño | Caso de Prueba (xUnit) |
|---|---|---|
| RF-01 | `LectorArchivoPares.Leer` | `LectorArchivoParesTests.LeeFormatoValido` |
| RF-02 | `ListaEnlazadaPares` | `ListaEnlazadaParesTests.AlmacenaYConservaOrden` |
| RF-03 | `CalculadoraRegresion.Calcular` ($\beta_0, \beta_1$) | `CalculadoraRegresionTests.CP01_Test1OficialSEI` |
| RF-04 | `CalculadoraRegresion.Calcular` ($r, r^2$) | `CalculadoraRegresionTests.CP02_Test2OficialSEI` |
| RF-05 | `CalculadoraRegresion.Calcular` ($y_k$) | `CalculadoraRegresionTests.CP03_Test3OficialSEI`, `CP04_Test4OficialSEI` |
| RF-06 | `ConsolaUI.MostrarResultados` | `ConsolaUITests.MuestraFormatoCorrecto` |
| RF-07 | Validaciones en Calculadora y Lector | `CalculadoraRegresionTests.LanzaExcepcionSiDatosMenorATres` |
| RNF-02 | `CultureInfo.InvariantCulture` | `LectorArchivoParesTests.LeePuntoDecimalSinAlterar` |
| RNF-03 | Precisión `double` $\pm 0.001$ | Validado en los 4 tests oficiales del SEI |

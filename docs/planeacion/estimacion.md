# Estimación de Tamaño y Recursos (PSP1 · Método PROBE)

Proyecto: **Programa 3 — Regresión Lineal y Correlación**  
Nivel: **PSP1 / PSP0.1**  
Fecha de estimación: **27/11/2026**

---

## 1. Datos históricos de referencia (Programas 1 y 2)

| Proyecto | Tamaño Real (LOC) | Tiempo Real (min) | Productividad (LOC/h) | Defectos |
|---|---:|---:|---:|---:|
| **Programa 1 (Media y Desv. Estándar)** | 137 | 342 | 24.0 | 9 |
| **Programa 2 (Contador de LOC)** | 259 | 119 | 130.8 | 2 |
| **Promedio Histórico Ponderado** | — | — | **52.3 LOC/h** | — |

Tal como se propuso en el **PIP #2** del Programa 2, para el Programa 3 utilizamos una productividad proyectada de **~50 a 60 LOC/hora**, reconociendo la madurez adquirida en la arquitectura en capas y en la sintaxis de C#.

---

## 2. Contabilidad de tamaño y código reutilizado (PROBE Size Accounting)

En PSP1, cuando se reutilizan componentes desarrollados previamente, se clasifican los tipos de tamaño:
* **Base Code ($B$):** Código base traído del Programa 1 (la estructura básica de `ListaEnlazada` y `Nodo`: ~25 LOC).
* **Deleted Code ($D$):** 0 LOC (no se borra código base).
* **Modified Code ($M$):** Modificación del nodo para guardar dos variables `(double X, double Y)` en lugar de un solo número: ~15 LOC.
* **Added Code ($A$):** Nuevo código desarrollado para cálculos de regresión, correlación, lector de pares y UI: ~195 LOC.
* **Total Added and Modified ($A + M$):** $195 + 15 = \mathbf{210 \text{ LOC}}$.

### Desglose conceptual por componentes:

| Componente / Parte | Tipo de Parte | Tipo Tamaño | Ítems est. | LOC Estimada |
|---|---|---|---|---|
| `ListaEnlazadaPares` + `NodoPar` | Dominio / Estructura | Base + Modificado | 4 | 35 LOC |
| `CalculadoraRegresion` ($\beta_0, \beta_1, r, r^2, y_k$) | Dominio / Cálculo | Añadido | 5 | 70 LOC |
| `ResultadoRegresion` (Record inmutable de resultados) | Dominio / Modelo | Añadido | 1 | 15 LOC |
| `LectorArchivoPares` (Lectura y validación de columnas $x, y$) | Infraestructura | Añadido | 3 | 45 LOC |
| `ConsolaUI` y `Aplicacion` (CLI, visualización de métricas y flujo) | Presentación / App | Añadido | 4 | 45 LOC |
| **Total Estimado de Tamaño** | — | — | **17 ítems** | **210 LOC** |

*Tamaño planificado total ($A + M$):* **210 LOC** (rango esperado: 190 a 240 LOC).

---

## 3. Estimación de tiempo de desarrollo

Aplicando la productividad proyectada recomendada por el PIP #2 (~50 LOC/hora):
$$\text{Tiempo base} = \frac{210 \text{ LOC}}{50 \text{ LOC/hora}} = 4.2 \text{ horas} = 252 \text{ minutos}$$

Agregando el tiempo de diseño matemático, preparación de los 4 casos de prueba oficiales de la Tabla 1 y contingencia:
* **Tiempo total planificado:** **420 minutos (7.0 horas)**.

### Distribución planificada por fases PSP1:

| Fase PSP1 | Actividades clave | % Plan | Minutos Planificados |
|---|---|---|---|
| **Planificación** | Lectura del kit SEI, análisis de fórmulas, RF/RNF, estimación PROBE | 10 % | 42 min |
| **Diseño** | Arquitectura 4 capas, pseudocódigo de fórmulas matemáticas, diagramas | 18 % | 76 min |
| **Código** | Implementación de lista enlazada doble, calculadora de regresión y UI | 32 % | 134 min |
| **Compilación** | Verificación de tipos y compilación limpia con 0 advertencias | 5 % | 21 min |
| **Pruebas** | Suite xUnit con los 4 tests oficiales del SEI y pruebas de borde | 25 % | 105 min |
| **Post-Mortem** | Medición con Contador de LOC, informe PPS y propuesta PIP #3 | 10 % | 42 min |
| **Total** | — | **100 %** | **420 min (7.0 h)** |

---

## 4. Criterio de salida de la fase de Planificación

Para cerrar la fase de Planificación:
1. Requisitos documentados (`requisitos.md`) con las fórmulas y los 4 casos de prueba del kit.
2. Archivos de datos históricos preparados en `datos/` (`test1` a `test4`).
3. Estimación PROBE documentada (`estimacion.md`) con contabilidad de reuso ($B, M, A$).
4. Repositorio Git inicializado con commit: `planeacion: requisitos RF/RNF, datos SEI y estimacion PROBE`.

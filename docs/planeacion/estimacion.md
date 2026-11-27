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

## 2. Diseño conceptual y estimación de partes (PROBE)

| Componente / Parte | Tipo de Parte | Ítems estimados | LOC Estimada (Proxy) |
|---|---|---|---|
| `ListaEnlazadaPares` + `NodoPar` (reutilización y mejora del Prog 1) | Dominio / Estructura | 4 | 35 LOC |
| `CalculadoraRegresion` ($\beta_0, \beta_1, r, r^2, y_k$) | Dominio / Cálculo | 5 | 70 LOC |
| `ResultadoRegresion` (Record inmutable de resultados) | Dominio / Modelo | 1 | 15 LOC |
| `LectorArchivoPares` (Lectura y validación de columnas $x, y$) | Infraestructura | 3 | 45 LOC |
| `ConsolaUI` y `Aplicacion` (CLI, visualización de métricas y flujo) | Presentación / App | 4 | 45 LOC |
| **Total Estimado de Tamaño** | — | **17 ítems** | **210 LOC** |

*Tamaño planificado total:* **210 LOC** (rango esperado: 190 a 240 LOC).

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
1. Requisitos documentados (`requisitos.md`) con las fórmulas y casos de prueba del kit.
2. Estimación PROBE documentada (`estimacion.md`).
3. Repositorio Git inicializado con commit: `planeacion: requisitos RF/RNF y estimacion PROBE`.

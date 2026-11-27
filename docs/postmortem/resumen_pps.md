# Postmortem · Resumen del Plan del Proyecto (PSP1 Project Plan Summary)

| Campo | Valor |
|---|---|
| **Estudiante** | Jhojan Camilo |
| **Programa** | 3 · Regresión Lineal y Correlación |
| **Nivel / Lenguaje** | PSP1 / PSP0.1 · C# (.NET 9) |
| **Fecha** | 27 de noviembre de 2026 |
| **Entorno** | Windows 11 · Antigravity IDE / .NET 9 SDK |

---

## 1. Tiempo en fase (minutos)

| Fase PSP1 | Plan (minutos) | Real (minutos) | % del Real | Diferencia (Real - Plan) |
|---|---:|---:|---:|---:|
| **Planificación** | 42 | 15 | 14.7 % | -27 |
| **Diseño** | 75 | 25 | 24.5 % | -50 |
| **Código** | 135 | 25 | 24.5 % | -110 |
| **Compilación** | 21 | 4 | 3.9 % | -17 |
| **Pruebas** | 105 | 18 | 17.6 % | -87 |
| **Post-Mortem** | 42 | 15 | 14.7 % | -27 |
| **Total** | **420** | **102** | **100 %** | **-318** |

> **Análisis del tiempo:** El tiempo real invertido fue de 102 minutos (~1.7 horas) frente a los 420 minutos planificados por PROBE. La inversión exhaustiva en la fase de Diseño (pseudocódigo en $O(n)$, tablas de traza y separación en 4 capas) permitió una codificación sin bloqueos y una compilación con 0 errores, reduciendo drásticamente los tiempos de depuración.

---

## 2. Tamaño del programa (Medido con el Programa 2 — Contador de LOC)

El tamaño del código fue medido directamente por el ejecutable de nuestro **Programa 2 (Contador de LOC)**:

### 2.1 Código de Producción (`src/Programa3.RegresionLineal`)

| Parte (Clase / Módulo) | Cantidad de Ítems (Métodos) | LOC Medidas |
|---|---:|---:|
| `Aplicacion` | 2 | 34 |
| `CalculadoraRegresion` | 5 | 48 |
| `ListaEnlazadaPares` | 6 | 25 |
| `NodoPar` | 1 | 8 |
| `ResultadoRegresion` | 1 | 8 |
| `DatosInvalidosException` | 2 | 3 |
| `LectorArchivoPares` | 4 | 45 |
| `ConsolaUI` | 6 | 41 |
| `Program` | 1 | 2 |
| **TOTAL PRODUCCIÓN** | **28** | **214** |

### 2.2 Suite de Pruebas Unitarias (`tests/Programa3.RegresionLineal.Tests`)

| Parte (Clase de Pruebas) | Cantidad de Ítems (Métodos) | LOC Medidas |
|---|---:|---:|
| `AplicacionTests` | 6 | 61 |
| `CalculadoraRegresionEdgeCasesTests` | 4 | 43 |
| `LectorArchivoParesTests` | 8 | 67 |
| `ListaEnlazadaParesTests` | 5 | 45 |
| `RegresionLinealOficialTests` | 9 | 102 |
| **TOTAL PRUEBAS** | **32** | **318** |

### 2.3 Resumen y Precisión de Estimación PROBE

| Métrica | Estimación Plan (PROBE) | Valor Real Medido | Error de Estimación |
|---|---:|---:|---:|
| **LOC de Producción ($A + M$)** | 210 LOC | 214 LOC | **+1.9 %** (Excelente precisión) |
| **LOC de Pruebas** | — | 318 LOC | — |
| **Total LOC Desarrolladas** | 210 LOC | 532 LOC | — |

* **Productividad neta (código de producción):** 214 LOC / 1.70 h = **125.9 LOC / hora**.
* **Productividad total del proyecto:** 532 LOC / 1.70 h = **312.9 LOC / hora**.

### 2.4 Contabilidad Formal de Tamaño SEI (Size Accounting Form)

| Categoría de Tamaño SEI | Símbolo | Estimado (Plan) | Real (Post-Mortem) | Variación |
|---|:---:|---:|---:|---:|
| **Base** (ListaEnlazada del Programa 1) | $B$ | 25 | 25 | 0 |
| **Borradas** | $D$ | 0 | 0 | 0 |
| **Modificadas** | $M$ | 15 | 15 | 0 |
| **Agregadas** | $A$ | 195 | 199 | +4 |
| **Reutilizadas** | $R$ | 0 | 0 | 0 |
| **Total Agregadas y Modificadas** | $A + M$ | **210** | **214** | **+1.9 %** |
| **Total del Programa** | $T = B - D + A$ | **220** | **224** | **+1.8 %** |

---

## 3. Resumen de Defectos (*Defect Log*)

| # | Fase Inyección | Fase Remoción | Tipo Defecto | Min Corrección | Descripción |
|---|---|---|---|---:|---|
| — | — | — | — | 0 min | Cero defectos en compilación y cero defectos en pruebas. |
| **Total** | — | — | — | **0 min** | **0 defectos totales** |

* **Densidad de defectos:** 0 defectos / 0.214 KLOC = **0.0 defectos / KLOC**.
* Este resultado evidencia el principio fundamental del PSP: la prevención sistemática de defectos en Planificación y Diseño elimina la necesidad de retrabajos en Compilación y Pruebas.

---

## 4. Verificación de consistencia y entrega (Checklist SEI)

- [x] El programa fue desarrollado siguiendo estrictamente las 6 fases de PSP1.
- [x] La lista enlazada del Programa 1 fue evolucionada exitosamente a `ListaEnlazadaPares` para pares $(x, y)$.
- [x] Se validaron los 4 casos oficiales de la Tabla 2 del SEI dentro de la tolerancia de $\pm 0.001$:
  - Test 1 (Proxy vs Actual LOC): $\beta_0 = -22.55, \beta_1 = 1.7279, r = 0.9545, r^2 = 0.9111, y_k = 644.429$.
  - Test 2 (Proxy vs Actual Hours): $\beta_0 = -4.039, \beta_1 = 0.1681, r = 0.9333, r^2 = 0.8711, y_k = 60.858$.
  - Test 3 (Plan vs Actual LOC): $\beta_0 = -23.92, \beta_1 = 1.43097, r = 0.9631, r^2 = 0.9276, y_k = 528.4294$.
  - Test 4 (Plan vs Actual Hours): $\beta_0 = -4.604, \beta_1 = 0.140164, r = 0.9480, r^2 = 0.8988, y_k = 49.4994$.
- [x] Se ejecutaron 29 pruebas unitarias e integrales en xUnit con 100% de éxito.
- [x] Se midió el código fuente utilizando el Programa 2 (Contador de LOC).
- [x] Se generaron evidencias de salida en `docs/pruebas/evidencias/`.
- [x] Cada fase del PSP cuenta con su respectivo commit en el repositorio Git.

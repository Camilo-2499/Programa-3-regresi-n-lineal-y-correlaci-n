# Informe de Pruebas — Programa 3: Regresión Lineal y Correlación

**Fecha:** 27 de Noviembre de 2026  
**Fase PSP:** Pruebas (Test)  
**Total de Casos Ejecutados:** 29  
**Pruebas Superadas:** 29 (100%)  
**Pruebas Fallidas:** 0 (0%)  
**Defectos Registrados en Pruebas:** 0  

---

## 1. Resumen Comparativo de Resultados Oficiales del SEI

A continuación se contrastan los valores esperados por la especificación oficial del SEI (Tabla 2) contra los calculados por el **Programa 3**:

| Prueba | Métrica | Valor Esperado (SEI) | Valor Calculado (Programa 3) | Diferencia Absoluta | Estado |
|---|---|---:|---:|---:|:---:|
| **Test 1** (Proxy vs Actual LOC) | $\beta_0$ | -22.55 | -22.5525 | 0.0025 | **SUPERADO** |
| | $\beta_1$ | 1.7279 | 1.7279 | 0.0000 | **SUPERADO** |
| | $r_{x,y}$ | 0.9545 | 0.9545 | 0.0000 | **SUPERADO** |
| | $r^2$ | 0.9111 | 0.9111 | 0.0000 | **SUPERADO** |
| | $y_k$ ($x_k = 386$) | 644.429 | 644.4294 | 0.0004 | **SUPERADO** |
| **Test 2** (Proxy vs Actual Hours) | $\beta_0$ | -4.039 | -4.0389 | 0.0001 | **SUPERADO** |
| | $\beta_1$ | 0.1681 | 0.1681 | 0.0000 | **SUPERADO** |
| | $r_{x,y}$ | 0.9333 | 0.9333 | 0.0000 | **SUPERADO** |
| | $r^2$ | 0.8711 | 0.8711 | 0.0000 | **SUPERADO** |
| | $y_k$ ($x_k = 386$) | 60.858 | 60.8580 | 0.0000 | **SUPERADO** |
| **Test 3** (Plan vs Actual LOC) | $\beta_0$ | -23.92 | -23.9239 | 0.0039 | **SUPERADO** |
| | $\beta_1$ | 1.43097 | 1.43097 | 0.0000 | **SUPERADO** |
| | $r_{x,y}$ | 0.9631 | 0.9631 | 0.0000 | **SUPERADO** |
| | $r^2$ | 0.9276 | 0.9276 | 0.0000 | **SUPERADO** |
| | $y_k$ ($x_k = 386$) | 528.4294 | 528.4294 | 0.0000 | **SUPERADO** |
| **Test 4** (Plan vs Actual Hours) | $\beta_0$ | -4.604 | -4.6037 | 0.0003 | **SUPERADO** |
| | $\beta_1$ | 0.140164 | 0.140164 | 0.0000 | **SUPERADO** |
| | $r_{x,y}$ | 0.9480 | 0.9480 | 0.0000 | **SUPERADO** |
| | $r^2$ | 0.8988 | 0.8988 | 0.0000 | **SUPERADO** |
| | $y_k$ ($x_k = 386$) | 49.4994 | 49.4994 | 0.0000 | **SUPERADO** |

---

## 2. Resumen de la Suite Automatizada xUnit

Se ejecutaron 29 pruebas unitarias e integrales organizadas en 5 clases de prueba:

1. **`RegresionLinealOficialTests` (8 pruebas):**
   - 4 pruebas unitarias en memoria para los Tests 1 al 4.
   - 4 pruebas parametrizadas cargando directamente los archivos de datos en `datos/`.
2. **`ListaEnlazadaParesTests` (5 pruebas):**
   - Inserción en lista vacía, incremento de contador, preservación de orden FIFO, método `Vaciar()`, enumeración con `foreach`.
3. **`LectorArchivoParesTests` (6 pruebas):**
   - Formato estándar con comas y espacios, comentarios multilínea e inline (`//`, `#`), archivo inexistente, ruta vacía, línea con 1 solo dato, valores no numéricos.
4. **`CalculadoraRegresionEdgeCasesTests` (4 pruebas):**
   - Mínimo de datos $N < 3$, varianza nula en $X$, varianza nula en $Y$, colinealidad perfecta ($r = 1.0$).
5. **`AplicacionTests` (6 pruebas):**
   - Ejecución completa CLI con argumentos posicionales y banderas `--xk`, captura de excepciones y control de códigos de salida (0 y 1), interacción con consola.

### Resultado de la Ejecución
```text
Serie de pruebas para Programa3.RegresionLineal.Tests.dll (.NETCoreApp,Version=v9.0)
Correctas! - Con error: 0, Superado: 29, Omitido: 0, Total: 29, Duración: 77 ms
```

---

## 3. Conclusión de la Fase de Pruebas

- **Conformidad con Requisitos:** Todos los requisitos funcionales (RF-01 a RF-07) y no funcionales (RNF-01 a RNF-07) han sido validados exhaustivamente.
- **Calidad del Software:** Cero discrepancias matemáticas y cero excepciones no controladas.
- **Evidencias Generadas:** Guardadas formalmente en `docs/pruebas/evidencias/`:
  - `test1_salida.txt`
  - `test2_salida.txt`
  - `test3_salida.txt`
  - `test4_salida.txt`
  - `ejecucion_pruebas_unitarias.txt`

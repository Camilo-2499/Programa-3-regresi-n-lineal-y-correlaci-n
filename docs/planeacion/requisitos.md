# Programa 3 · Regresión Lineal y Correlación — Requisitos

Fuente: *Assignment Kit for Program 3* (SEI, Carnegie Mellon University). Nivel PSP1 / PSP0.1.

## Enunciado

Utilizando el proceso PSP1, desarrollar un programa en C# que:
1. Calcule los parámetros de **regresión lineal** $\beta_0$ y $\beta_1$ para un conjunto de $n$ pares de datos reales $(x_i, y_i)$.
2. Calcule el coeficiente de **correlación** $r_{x,y}$ y su cuadrado $r^2$.
3. Dada una estimación $x_k$, calcule la predicción mejorada $y_k = \beta_0 + \beta_1 x_k$.
4. Mejore la **lista enlazada** desarrollada en el Programa 1 para almacenar los $n$ pares de datos, donde cada nodo guarde dos números reales $(x, y)$.

---

## Tabla 1: Datos Históricos Oficiales del SEI (10 Programas)

| Programa | Estimated Proxy Size | Plan Added & Modified | Actual Added & Modified | Actual Dev. Hours |
|---|---:|---:|---:|---:|
| 1 | 130 | 163 | 186 | 15.0 |
| 2 | 650 | 765 | 699 | 69.9 |
| 3 | 99 | 141 | 132 | 6.5 |
| 4 | 150 | 166 | 272 | 22.4 |
| 5 | 128 | 137 | 291 | 28.4 |
| 6 | 302 | 355 | 331 | 65.9 |
| 7 | 95 | 136 | 199 | 19.4 |
| 8 | 945 | 1206 | 1890 | 198.7 |
| 9 | 368 | 433 | 788 | 38.8 |
| 10 | 961 | 1130 | 1601 | 138.2 |

*Para el Programa 11, la estimación proxy es:* $x_k = 386$ LOC.

Archivos de prueba generados en `datos/`:
* `datos/test1_proxy_vs_actual_loc.txt`: Proxy vs Actual Added/Modified LOC.
* `datos/test2_proxy_vs_actual_hours.txt`: Proxy vs Actual Dev Hours.
* `datos/test3_plan_vs_actual_loc.txt`: Plan Added/Modified vs Actual Added/Modified LOC.
* `datos/test4_plan_vs_actual_hours.txt`: Plan Added/Modified vs Actual Dev Hours.

---

## Tabla 2: Resultados Esperados Oficiales del SEI (Tolerancia $\pm 0.001$)

| Prueba | Variable $x$ | Variable $y$ | $\beta_0$ | $\beta_1$ | $r_{x,y}$ | $r^2$ | $y_k$ ($x_k = 386$) |
|---|---|---|---:|---:|---:|---:|---:|
| **Test 1** | Estimated Proxy Size | Actual Added/Modified | -22.55 | 1.7279 | 0.9545 | 0.9111 | 644.429 |
| **Test 2** | Estimated Proxy Size | Actual Dev. Hours | -4.039 | 0.1681 | 0.9333 | 0.8711 | 60.858 |
| **Test 3** | Plan Added/Modified | Actual Added/Modified | -23.92 | 1.43097 | 0.9631 | 0.9276 | 528.4294 |
| **Test 4** | Plan Added/Modified | Actual Dev. Hours | -4.604 | 0.140164 | 0.9480 | 0.8988 | 49.4994 |

---

## Preguntas resueltas antes de estimar

| # | Pregunta | Respuesta (fuente / decisión) |
|---|---|---|
| P1 | ¿De dónde se leen los pares de datos $(x, y)$? | De un archivo de texto con dos columnas separadas por comas, espacios o tabulaciones, o por argumento de línea de comandos. |
| P2 | ¿Se puede usar `List<(double, double)>` de .NET? | No; el requisito del kit exige explícitamente **mejorar la lista enlazada propia del Programa 1** para almacenar pares de reales $(x, y)$. |
| P3 | ¿Qué estimación proxy $x_k$ se utiliza para las pruebas? | $x_k = 386$, según la especificación del SEI para predecir el Programa 11. |
| P4 | ¿Qué precisión decimal se debe mostrar y validar? | Al menos 4 decimales para coeficientes y 3 decimales para $y_k$, con tolerancia de $\pm 0.001$ frente a la Tabla 2 del SEI. |
| P5 | ¿Cómo se calculan $\beta_1$ y $\beta_0$? | $\beta_1 = \frac{\sum x_i y_i - n \cdot \bar{x} \cdot \bar{y}}{\sum x_i^2 - n \cdot \bar{x}^2}$, $\quad \beta_0 = \bar{y} - \beta_1 \cdot \bar{x}$. |
| P6 | ¿Cómo se calcula la correlación $r_{x,y}$? | $r_{x,y} = \frac{n \sum x_i y_i - \sum x_i \sum y_i}{\sqrt{[n \sum x_i^2 - (\sum x_i)^2][n \sum y_i^2 - (\sum y_i)^2]}}$, $\quad r^2 = (r_{x,y})^2$. |

---

## Requisitos funcionales

| Id | Requisito | Criterio de aceptación |
|---|---|---|
| RF-01 | Leer pares de datos reales $(x, y)$ desde archivo de texto. | Procesa filas con dos valores numéricos por línea; tolera líneas en blanco y espacios. |
| RF-02 | Almacenar pares $(x, y)$ en una lista enlazada propia mejorada. | La clase `ListaEnlazadaPares` almacena nodos con dos valores reales (`X`, `Y`) preservando el orden. |
| RF-03 | Calcular los parámetros de regresión $\beta_0$ y $\beta_1$. | Coincidencia con Tabla 2 del SEI: Test 1 ($\beta_0 = -22.55, \beta_1 = 1.7279$), Test 2 ($\beta_0 = -4.039, \beta_1 = 0.1681$). |
| RF-04 | Calcular los coeficientes de correlación $r_{x,y}$ y $r^2$. | Test 1 ($r = 0.9545, r^2 = 0.9111$), Test 2 ($r = 0.9333, r^2 = 0.8711$). |
| RF-05 | Calcular la predicción proyectada $y_k = \beta_0 + \beta_1 \cdot x_k$. | Con $x_k = 386$: Test 1 ($y_k = 644.429$), Test 2 ($y_k = 60.858$). |
| RF-06 | Presentar resultados en pantalla con formato estructurado. | Imprime $n, \beta_0, \beta_1, r_{x,y}, r^2, x_k, y_k$ con etiquetas claras y alineadas. |
| RF-07 | Validar entradas y evitar divisiones por cero o raíces negativas. | Si $n < 3$, o si el denominador de $\beta_1$ o $r$ es cero (varianza nula): mensaje de error claro en español y salida 1. |

---

## Requisitos no funcionales

| Id | Requisito | Criterio de aceptación |
|---|---|---|
| RNF-01 | Plataforma y lenguaje. | Aplicación de consola en C# (.NET 9), ejecutable en Windows y Linux. |
| RNF-02 | Independencia de cultura regional. | Cultura invariante: interpreta punto decimal (`15.0`) correctamente en cualquier sistema. |
| RNF-03 | Precisión de cálculo de punto flotante. | Cálculos con `double` con diferencias $\le 0.001$ frente a las tablas oficiales del SEI. |
| RNF-04 | Arquitectura limpia en capas. | Separación en Dominio, Infraestructura, Aplicación y Presentación. |
| RNF-05 | Estándar de codificación. | Métodos $\le 30$ LOC, manejo de nulos activado (`Nullable enable`), sin advertencias de compilador. |
| RNF-06 | Pruebas automatizadas. | Suite xUnit que valida los 4 tests oficiales del kit y casos de límites y excepciones. |
| RNF-07 | Trazabilidad PSP1. | Un commit en Git al cierre de cada fase (planeación, diseño, código, compilación, pruebas, postmortem). |

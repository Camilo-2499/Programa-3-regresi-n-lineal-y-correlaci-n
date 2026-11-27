# Postmortem · Propuesta de Mejora del Proceso (PIP #3)

| Campo | Valor |
|---|---|
| **Estudiante** | Jhojan Camilo |
| **Programa** | 3 · Regresión Lineal y Correlación (PSP1 / PSP0.1) |
| **Fecha** | 27 de noviembre de 2026 |

---

## 1. Evaluación de las propuestas del PIP #2 (del Programa 2)

| Propuesta previa (PIP #2) | Resultado en Programa 3 | Estado |
|---|---|---|
| *1. Considerar márgenes de parsing y cálculo en PROBE.* | La estimación fue extraordinariamente exacta: 210 LOC estimadas vs 214 LOC reales (**error de solo +1.9%**, frente al +32.8% del Programa 2). | **Cumplida con éxito sobresaliente** |
| *2. Recalcular productividad base con datos históricos.* | La productividad se mantuvo sólida y estable en ~126 LOC/h de código de producción. | **Cumplida con éxito** |
| *3. Separar la etapa de captura de datos de la etapa de evaluación de reglas/cálculo.* | Se implementó el cálculo en $O(n)$ en `CalculadoraRegresion` con acumuladores independientes y validaciones previas de varianza. Resultado: **0 defectos lógicos**. | **Cumplida con éxito** |

---

## 2. Nuevas propuestas de mejora para el Programa 4 (Integración Numérica)

| # | Problema / Oportunidad detectada | Propuesta de mejora | Prioridad | Medición para el Programa 4 |
|---|---|---|---|---|
| **1** | **Alineación de algoritmos iterativos numéricos:** El Programa 4 implementará la regla de Simpson y aproximaciones por integración numérica, las cuales requieren convergencia iterativa ($\epsilon$). | Diseñar en la fase de Diseño la condición de parada con tolerancia explícita y número máximo de particiones para evitar ciclos infinitos. | Alta | Cero bucles divergentes en pruebas unitarias del Programa 4. |
| **2** | **Desacoplamiento de funciones matemáticas:** En Programa 3 los cálculos operaban sobre pares discretos; en Programa 4 se evaluarán funciones continuas $f(x)$ (ej. distribución t de Student). | Utilizar delegados funcionales (`Func<double, double>`) para permitir integrar cualquier función matemática sin duplicar el algoritmo de Simpson. | Alta | Reutilización de 1 único método de integración para todas las funciones evaluadas. |
| **3** | **Automatización de medición de LOC:** En este programa se ejecutó manualmente el comando del Programa 2 para medir las líneas. | Crear un script de automatización (`scripts/medir_loc.ps1`) en el Programa 4 que invoque el Contador de LOC de Programa 2 y genere la tabla Markdown del PPS de forma automática. | Media | Reducción del tiempo de Post-Mortem a $\le 10$ minutos. |

---

## 3. Conclusión del Ingeniero

El Programa 3 representó un hito en la madurez del proceso personal:
1. **Precisión de estimación PROBE histórica:** La desviación de tamaño fue de solo **+1.9%** (210 LOC estimadas vs 214 LOC reales), demostrando que la base de datos histórica de Programas 1 y 2 permitió calibrar el modelo con rigor científico.
2. **Cero defectos (*Zero-Defect Quality*):** Cero errores en compilación y cero errores en pruebas gracias a la solidez de la arquitectura en 4 capas y el pseudocódigo formal desarrollado antes de codificar.
3. **Conformidad total con el SEI:** Todas las predicciones de regresión para $x_k = 386$ y correlaciones $r, r^2$ coincidieron con exactitud matemática frente a los requerimientos oficiales.

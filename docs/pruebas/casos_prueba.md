# Casos de Prueba — Programa 3: Regresión Lineal y Correlación

**Proyecto:** Programa 3 — Regresión Lineal y Correlación  
**Nivel de Proceso:** PSP1 / PSP0.1  
**Framework de Pruebas:** xUnit 2.9.2 (.NET 9)  
**Tolerancia Aceptable:** $\pm 0.001$ frente a la Tabla 2 oficial del SEI  

---

## 1. Matriz de Casos de Prueba

| ID | Categoría | Componente Evaluado | Entrada | Salida Esperada | Criterio de Éxito |
|---|---|---|---|---|---|
| **CP-01** | Oficial SEI | Test 1: Proxy vs Actual LOC | `datos/test1_proxy_vs_actual_loc.txt`, $x_k = 386$ | $\beta_0 \approx -22.55$, $\beta_1 \approx 1.7279$, $r \approx 0.9545$, $r^2 \approx 0.9111$, $y_k \approx 644.429$ | Pasa ($\pm 0.001$) |
| **CP-02** | Oficial SEI | Test 2: Proxy vs Actual Hours | `datos/test2_proxy_vs_actual_hours.txt`, $x_k = 386$ | $\beta_0 \approx -4.039$, $\beta_1 \approx 0.1681$, $r \approx 0.9333$, $r^2 \approx 0.8711$, $y_k \approx 60.858$ | Pasa ($\pm 0.001$) |
| **CP-03** | Oficial SEI | Test 3: Plan vs Actual LOC | `datos/test3_plan_vs_actual_loc.txt`, $x_k = 386$ | $\beta_0 \approx -23.92$, $\beta_1 \approx 1.43097$, $r \approx 0.9631$, $r^2 \approx 0.9276$, $y_k \approx 528.4294$ | Pasa ($\pm 0.001$) |
| **CP-04** | Oficial SEI | Test 4: Plan vs Actual Hours | `datos/test4_plan_vs_actual_hours.txt`, $x_k = 386$ | $\beta_0 \approx -4.604$, $\beta_1 \approx 0.140164$, $r \approx 0.9480$, $r^2 \approx 0.8988$, $y_k \approx 49.4994$ | Pasa ($\pm 0.001$) |
| **CP-05** | Unitaria | ListaEnlazadaPares | Inserción vacía, 1 par, múltiples pares, vaciado, iteración FIFO | Conserva orden, `Cantidad` exacta, tipos `double` sin truncar | Pasa |
| **CP-06** | Integración | LectorArchivoPares | Delimitadores comas, espacios, tabs, comentarios `//` y `#` | Omite comentarios y líneas vacías; genera lista con pares válidos | Pasa |
| **CP-07** | Límite / Error | Validación de Entrada | Archivo inexistente, líneas con 1 sola columna, textos no numéricos | Lanza `DatosInvalidosException` con mensaje explicativo | Pasa |
| **CP-08** | Límite / Error | Casos Matemáticos Singulares | Lista con $n < 3$, todos $X$ iguales ($\text{Var}(X) = 0$), todos $Y$ iguales | Lanza `DatosInvalidosException` evitando división por cero o NaN | Pasa |
| **CP-09** | Matemático | Colinealidad Perfecta | Recta exacta $y = 2x + 1$ | $\beta_0 = 1.0, \beta_1 = 2.0, r = 1.0, r^2 = 1.0$ | Pasa |

---

## 2. Detalle de Casos Oficiales SEI (Tabla 1 y Tabla 2)

### Caso CP-01 (Test 1): Proxy Size vs Actual LOC
- **X:** Estimated Proxy Size $\{130, 650, 99, 150, 128, 302, 95, 945, 368, 961\}$
- **Y:** Actual Added & Modified LOC $\{186, 699, 132, 272, 291, 331, 199, 1890, 788, 1601\}$
- **Predicción requerida:** $x_k = 386$
- **Valores teóricos esperados:**
  - $\beta_0 = -22.55$
  - $\beta_1 = 1.7279$
  - $r_{x,y} = 0.9545$
  - $r^2 = 0.9111$
  - $y_k = 644.429$

### Caso CP-02 (Test 2): Proxy Size vs Actual Hours
- **X:** Estimated Proxy Size $\{130, 650, 99, 150, 128, 302, 95, 945, 368, 961\}$
- **Y:** Actual Development Hours $\{15.0, 69.9, 6.5, 22.4, 28.4, 65.9, 19.4, 198.7, 38.8, 138.2\}$
- **Predicción requerida:** $x_k = 386$
- **Valores teóricos esperados:**
  - $\beta_0 = -4.039$
  - $\beta_1 = 0.1681$
  - $r_{x,y} = 0.9333$
  - $r^2 = 0.8711$
  - $y_k = 60.858$

### Caso CP-03 (Test 3): Plan Added/Mod LOC vs Actual LOC
- **X:** Plan Added & Modified LOC $\{163, 765, 141, 166, 137, 355, 136, 1206, 433, 1130\}$
- **Y:** Actual Added & Modified LOC $\{186, 699, 132, 272, 291, 331, 199, 1890, 788, 1601\}$
- **Predicción requerida:** $x_k = 386$
- **Valores teóricos esperados:**
  - $\beta_0 = -23.92$
  - $\beta_1 = 1.43097$
  - $r_{x,y} = 0.9631$
  - $r^2 = 0.9276$
  - $y_k = 528.4294$

### Caso CP-04 (Test 4): Plan Added/Mod LOC vs Actual Hours
- **X:** Plan Added & Modified LOC $\{163, 765, 141, 166, 137, 355, 136, 1206, 433, 1130\}$
- **Y:** Actual Development Hours $\{15.0, 69.9, 6.5, 22.4, 28.4, 65.9, 19.4, 198.7, 38.8, 138.2\}$
- **Predicción requerida:** $x_k = 386$
- **Valores teóricos esperados:**
  - $\beta_0 = -4.604$
  - $\beta_1 = 0.140164$
  - $r_{x,y} = 0.9480$
  - $r^2 = 0.8988$
  - $y_k = 49.4994$

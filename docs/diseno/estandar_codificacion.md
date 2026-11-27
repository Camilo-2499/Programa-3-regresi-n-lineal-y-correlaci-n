# Estándar de Codificación C# — Programa 3

Proyecto: **Programa 3 — Regresión Lineal y Correlación**  
Nivel: **PSP1 / PSP0.1**  
Lenguaje: **C# (.NET 9)**  
Basado en: Convenciones oficiales de Microsoft y estándares de PSP.

---

## 1. Convenciones de Nomenclatura

| Elemento | Convención | Ejemplo Correcto | Incorrecto |
|---|---|---|---|
| Clases, Structs, Records | **PascalCase** | `CalculadoraRegresion`, `ListaEnlazadaPares` | `calculadora_regresion`, `Calc` |
| Métodos y Propiedades | **PascalCase** | `Calcular()`, `BetaCero`, `CantidadPares` | `calcular()`, `b0`, `get_pares()` |
| Parámetros y Variables locales | **camelCase** | `sumaCuadradosX`, `rutaArchivo` | `SCX`, `SumaX`, `p` |
| Campos privados | **_camelCase** | `_primero`, `_ultimo`, `_cantidad` | `primero`, `m_primero` |
| Constantes | **PascalCase** | `MinimoParesParaRegresion = 3` | `MIN = 3`, `minimo` |

---

## 2. Reglas Específicas para Cálculos Numéricos (PSP1)

| # | Regla | Justificación |
|---|---|---|
| **E-01** | Uso exclusivo de `double` para acumuladores y cálculos. | Previene desbordamientos o truncamiento entero en sumatorias $\sum x^2, \sum y^2, \sum xy$. |
| **E-02** | Cultura invariante obligatoria (`CultureInfo.InvariantCulture`). | Garantiza que `15.0` se lea como quince y no como ciento cincuenta en sistemas con configuración en español. |
| **E-03** | Validación estricta de denominadores antes de dividir. | Si $\sum x_i^2 - n \bar{x}^2 == 0$ (todos los $x$ idénticos), lanzar `DatosInvalidosException` en lugar de producir `Infinity` o `NaN`. |
| **E-04** | Validación de argumento dentro de la raíz cuadrada. | En el cálculo de $r_{x,y}$, verificar que el producto de denominadores sea $> 0$ antes de invocar `Math.Sqrt()`. |
| **E-05** | Nivel mínimo de pares $n \ge 3$. | Para que una regresión y correlación sean estadísticamente representativas en PSP (Script PROBE 4A/5A), se exigen al menos 3 puntos correlacionados. |

---

## 3. Reglas de Estructura y Mantenibilidad

* **E-06 (Métodos $\le 30$ LOC):** Cada método debe cumplir una única responsabilidad (por ejemplo, cálculo de sumatorias separado del cálculo de coeficientes).
* **E-07 (Manejo de nulos activado):** `<Nullable>enable</Nullable>` en el proyecto. No permitir referencias nulas sin validar (`ArgumentNullException.ThrowIfNull`).
* **E-08 (Cero advertencias):** `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`. Toda advertencia del compilador se trata como error.
* **E-09 (Independencia de Dominio):** Las clases de cálculo (`CalculadoraRegresion`, `ListaEnlazadaPares`) nunca invocan `Console.WriteLine` ni leen archivos del disco.

# PSP1 · Programa 3 — Regresión Lineal y Correlación

![.NET 9](https://img.shields.io/badge/.NET-9.0-blue.svg)
![C#](https://img.shields.io/badge/C%23-13-green.svg)
![Tests](https://img.shields.io/badge/xUnit-29%20Passed-brightgreen.svg)
![SEI Conformance](https://img.shields.io/badge/SEI%20PSP1-100%25%20Verified-success.svg)

**Curso:** Proceso Personal de Software (PSP1 / PSP0.1)  
**Estudiante:** Jhojan Camilo  
**Institución:** Carnegie Mellon University — Software Engineering Institute (SEI) Standard  
**Tecnología:** C# (.NET 9)  

---

## 1. Descripción del Proyecto

El **Programa 3** implementa el cálculo estadístico de **Regresión Lineal Simple** y el **Coeficiente de Correlación de Pearson ($r_{x,y}$ y $r^2$)**, diseñado para el método de estimación **PROBE (Proxy-Based Estimating)** del PSP1.

El sistema recibe un conjunto de pares de datos numéricos reales $(x_i, y_i)$ desde un archivo de texto o por línea de comandos, almacena la información en una colección lineal enlazada propia (`ListaEnlazadaPares`, evolución del Programa 1), calcula los parámetros de la recta de regresión:
$$y = \beta_0 + \beta_1 x$$
y proyecta el valor estimado $y_k$ para una estimación proxy de entrada $x_k$ (por defecto $x_k = 386$ LOC).

---

## 2. Resultados Oficiales del SEI (Validación Tabla 2)

Los 4 conjuntos de datos históricos de la **Tabla 1 del SEI** fueron procesados y contrastados con la **Tabla 2 oficial**, con tolerancia estricta de $\pm 0.001$:

| Caso Oficial SEI | Variable $X$ | Variable $Y$ | $\beta_0$ | $\beta_1$ | $r_{x,y}$ | $r^2$ | $y_k$ ($x_k = 386$) |
|---|---|---|---:|---:|---:|---:|---:|
| **Test 1** | Proxy Size Estimado | LOC Reales Agregadas/Modificadas | **-22.55** | **1.7279** | **0.9545** | **0.9111** | **644.429** |
| **Test 2** | Proxy Size Estimado | Horas Reales de Desarrollo | **-4.039** | **0.1681** | **0.9333** | **0.8711** | **60.858** |
| **Test 3** | LOC Planificadas | LOC Reales Agregadas/Modificadas | **-23.92** | **1.43097** | **0.9631** | **0.9276** | **528.4294** |
| **Test 4** | LOC Planificadas | Horas Reales de Desarrollo | **-4.604** | **0.140164** | **0.9480** | **0.8988** | **49.4994** |

---

## 3. Arquitectura del Software

El sistema sigue un diseño desacoplado en 4 capas de responsabilidad única:

```mermaid
graph TD
    UI[Presentacion / ConsolaUI] --> APP[Aplicacion / Orquestador]
    APP --> INFRA[Infraestructura / LectorArchivoPares]
    APP --> DOM[Dominio / CalculadoraRegresion]
    DOM --> LISTA[Dominio / ListaEnlazadaPares]
    LISTA --> NODO[Dominio / NodoPar]
    INFRA --> LISTA
```

- **Dominio:**
  - `NodoPar`: Nodo autorreferenciado que encapsula el par $(x, y)$.
  - `ListaEnlazadaPares`: Colección dinámica $O(1)$ en inserción con soporte de enumeración e inicializadores de colección.
  - `CalculadoraRegresion`: Algoritmo de sumatorias de una sola pasada $O(n)$ con blindaje ante varianza nula.
  - `ResultadoRegresion`: Registro inmutable consolidado con todas las métricas.
- **Infraestructura:**
  - `LectorArchivoPares`: Parser tolerante a espacios, comas, tabulaciones y comentarios (`//` y `#`).
  - `DatosInvalidosException`: Excepción de dominio para errores léxicos o matemáticos.
- **Presentación:**
  - `ConsolaUI`: Formato tabular con cultura invariante y precisión científica.
- **Aplicación:**
  - `Aplicacion` / `Program`: Análisis de argumentos (`--xk` y posicionales) y control de códigos de retorno.

---

## 4. Estructura del Repositorio

```text
├── datos/                                      # Archivos de prueba oficiales del SEI
│   ├── test1_proxy_vs_actual_loc.txt
│   ├── test2_proxy_vs_actual_hours.txt
│   ├── test3_plan_vs_actual_loc.txt
│   └── test4_plan_vs_actual_hours.txt
├── docs/                                       # Documentación de las 6 fases de PSP1
│   ├── planeacion/                             # Requisitos (RF/RNF) y Estimación PROBE
│   │   ├── requisitos.md
│   │   └── estimacion.md
│   ├── diseno/                                 # Arquitectura, Pseudocódigo y Estándar
│   │   ├── diseno.md
│   │   ├── pseudocodigo.md
│   │   └── estandar_codificacion.md
│   ├── pruebas/                                # Casos xUnit, informe de pruebas y evidencias
│   │   ├── casos_prueba.md
│   │   ├── informe_pruebas.md
│   │   └── evidencias/
│   └── postmortem/                             # Métricas finales PPS y PIP #3
│       ├── resumen_pps.md
│       └── pip.md
├── src/
│   └── Programa3.RegresionLineal/              # Código fuente de producción (.NET 9)
└── tests/
    └── Programa3.RegresionLineal.Tests/        # Suite automatizada xUnit (29 pruebas)
```

---

## 5. Instrucciones de Compilación y Ejecución

### Requisitos previos
- [.NET 9 SDK](https://dotnet.microsoft.com/download) instalado en el sistema.

### Compilación limpia
```bash
dotnet build --configuration Release
```

### Ejecución de Pruebas Unitarias
```bash
dotnet test --verbosity normal
```
*Total: 29 pruebas superadas (100% éxito).*

### Ejecución con datos de prueba
```bash
# Test 1 oficial con xk = 386 por defecto:
dotnet run --project src/Programa3.RegresionLineal -- datos/test1_proxy_vs_actual_loc.txt

# Test 2 oficial con xk explícito:
dotnet run --project src/Programa3.RegresionLineal -- datos/test2_proxy_vs_actual_hours.txt 386

# Modo bandera --xk:
dotnet run --project src/Programa3.RegresionLineal -- --xk 386 datos/test3_plan_vs_actual_loc.txt
```

---

## 6. Métricas Finales de Proceso (PSP1)

- **LOC Estimadas (PROBE):** 210 LOC
- **LOC Reales Medidas (con Programa 2):** 214 LOC
- **Precisión de Estimación:** **98.1%** (Desviación de solo +1.9%)
- **Defectos en Compilación:** 0
- **Defectos en Pruebas:** 0
- **Tiempo Total de Desarrollo:** 102 minutos (~1.7 horas)

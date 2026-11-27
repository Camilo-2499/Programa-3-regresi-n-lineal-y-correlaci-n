<#
.SYNOPSIS
    Script de automatización para medir las líneas de código (LOC) del Programa 3
    utilizando el ejecutable del Programa 2 (Contador de LOC).
.DESCRIPTION
    Ejecuta el Programa 2 sobre el código fuente de producción (src) y la suite de pruebas (tests),
    mostrando el desglose de partes, métodos y tamaño total según el estándar PSP1.
#>

$ErrorActionPreference = "Stop"

$rutaPrograma2 = "C:\Users\jhoja\Downloads\Programa 2 - Contador de LOC\src\Programa2.ContadorLOC"
$rutaSrc = Join-Path $PSScriptRoot "..\src\Programa3.RegresionLineal"
$rutaTests = Join-Path $PSScriptRoot "..\tests\Programa3.RegresionLineal.Tests"

Write-Host "================================================================================" -ForegroundColor Cyan
Write-Host "          MEDICIÓN AUTOMATIZADA DE TAMAÑO LOC CON PROGRAMA 2" -ForegroundColor Cyan
Write-Host "================================================================================" -ForegroundColor Cyan

if (-not (Test-Path $rutaPrograma2)) {
    Write-Error "No se encontró el proyecto del Programa 2 en: $rutaPrograma2"
    exit 1
}

Write-Host "`n1. Midiendo código de producción (src/):" -ForegroundColor Yellow
dotnet run --project $rutaPrograma2 -- $rutaSrc

Write-Host "`n2. Midiendo suite de pruebas (tests/):" -ForegroundColor Yellow
dotnet run --project $rutaPrograma2 -- $rutaTests

Write-Host "`nMedición completada exitosamente." -ForegroundColor Green

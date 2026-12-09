# Registro de Mantenimiento

Aplicación de consola en **C# (.NET 8)** para registrar mantenimientos **preventivos y correctivos** de equipos de cómputo y guardar el historial en un archivo CSV.

Proyecto de portafolio de **Luis Mario Medina Bucio** — Técnico Analista Programador, Colima, México.

## Qué hace

- Registra un mantenimiento con: fecha y hora, equipo, tipo (preventivo o correctivo), descripción del trabajo y nombre del técnico.
- Guarda todos los registros en el archivo `mantenimientos.csv`, que se crea automáticamente al iniciar el programa.
- Muestra el historial completo de mantenimientos.
- Permite buscar los mantenimientos de un equipo en específico (por ejemplo, `PC-Recepción` o `Laptop-05`).

## Requisitos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) o superior.
- No usa dependencias externas.

## Cómo compilar y ejecutar

```bash
dotnet run
```

Al iniciar verás un menú:

```text
1. Registrar mantenimiento
2. Ver historial completo
3. Buscar mantenimientos por equipo
4. Salir
```

## Formato del archivo CSV

El historial se guarda en `mantenimientos.csv`, con columnas separadas por `;`:

```csv
Fecha;Equipo;Tipo;Descripcion;Tecnico
2026-12-08 20:00;PC-Recepción;Preventivo;Limpieza interna y actualización de antivirus;Luis Mario Medina Bucio
2026-12-09 10:30;Laptop-05;Correctivo;Cambio de disco duro y reinstalación del sistema;Luis Mario Medina Bucio
```

El archivo se puede abrir en Excel o en cualquier programa de hojas de cálculo para llevar el control de los equipos.

## Ejemplo de uso

```text
===== REGISTRAR MANTENIMIENTO =====
Fecha: 08/12/2026 20:00

Equipo (ej. PC-Recepción, Laptop-05): PC-Ventas
Tipo de mantenimiento:
  1. Preventivo (limpieza, revisión, actualización)
  2. Correctivo (reparación de una falla)
Elige 1 o 2: 1
Descripción del trabajo realizado: Limpieza de ventiladores y revisión de cables
Técnico que realizó el mantenimiento: Luis Mario Medina Bucio

Mantenimiento registrado correctamente.
```

## Qué demuestra

- Registro y seguimiento de mantenimientos **preventivos y correctivos**, tal como se hace en un trabajo de técnico en sistemas.
- Guardado y lectura de datos en archivos CSV.
- Búsqueda y filtrado de registros.
- Programación estructurada en C# con menús de consola y validación de datos.

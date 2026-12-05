# CalculadoraWF · Sistema de Inventario de Materiales Escolares

## Idea del proyecto

Un sistema de escritorio para llevar el **inventario de materiales escolares** (lápices, cuadernos, mochilas, instrumentos de geometría, material didáctico, etc.).
Permite registrar cada material con su categoría, marca, código de barras y niveles de existencia, y saber de un vistazo qué hay disponible.

El sistema está dividido en un **cliente Windows Forms** y un **servidor (API REST)** que guarda la información en **SQL Server**, de modo que los datos no se pierden al cerrar la aplicación y la lógica del negocio vive en un solo lugar.

## Objetivos

- Centralizar el registro de los materiales escolares en una base de datos.
- Evitar datos incorrectos con reglas de validación en el servidor.
- Controlar la existencia de cada material: mínima, máxima y cantidad actual.
- Aplicar los conceptos de Programación Orientada a Objetos (clases, constructores, clases abstractas, sobrecargas) dentro de una arquitectura en capas y distribuida.

## Funcionalidades

| Funcionalidad | Descripción |
|---|---|
| Registrar material | Nombre, descripción, categoría, marca, existencia mínima y máxima, cantidad y código de barras. |
| Editar material | Modifica cualquier dato de un material existente. |
| Eliminar material | Con confirmación previa. |
| Listar materiales | Tabla con todos los materiales y su fecha de ingreso. |
| Filtrar | Por categoría y/o por marca, con botón para limpiar filtros. |
| Validar datos | Nombre ≤ 50 caracteres, descripción ≤ 100, mínima ≤ máxima, cantidad entre 0 y la máxima, código de barras de 12 caracteres alfanuméricos. |

## Arquitectura

```
┌──────────────────────────────┐   HTTP + JSON   ┌───────────────────────────────────────────┐
│ CalculadoraWF (WinForms)     │ ──────────────► │ CalculadoraWF.Api (ASP.NET Core)          │
│ Capa de Presentación         │                 │   └► CalculadoraWF.Business  (Negocio)    │
└──────────────────────────────┘                 │        └► CalculadoraWF.DataAccess (Datos)│──► SQL Server
              │                                  └───────────────────────────────────────────┘
              └──────── CalculadoraWF.Entities (Entidades compartidas) ────────┘
```

| Proyecto | Capa | Contenido |
|---|---|---|
| `CalculadoraWF.Entities` | Entidades | `InventoryItem` (abstracta), `Material`, `MaterialOptions` |
| `CalculadoraWF.DataAccess` | Datos | `MaterialRepository` (ADO.NET + SQL Server) |
| `CalculadoraWF.Business` | Negocio | `MaterialService`, `MaterialValidator` |
| `CalculadoraWF.Api` | Servicio | `MaterialsController` (`api/materials`) |
| `CalculadoraWF` | Presentación | `Form1`, `AddMaterial`, `MaterialApiClient` |

El diagrama completo (arquitectura y diagrama de clases) está en [`diagrama-proyecto.html`](diagrama-proyecto.html) y la presentación en [`presentacion.html`](presentacion.html).

## Cómo ejecutarlo

1. Tener SQL Server en `localhost` (la cadena de conexión está en `CalculadoraWF.Api/appsettings.json`). La base `InventarioEscolar` y la tabla `Materials` se crean solas la primera vez.
2. Ejecutar `CalculadoraWF.Api` (queda escuchando en `http://localhost:5080`).
3. Ejecutar `CalculadoraWF`.

En Visual Studio: clic derecho en la solución → **Configurar proyectos de inicio** → **Varios proyectos de inicio** → marcar *Iniciar* en `CalculadoraWF.Api` y `CalculadoraWF`.

Requisitos: .NET 10 SDK y SQL Server.

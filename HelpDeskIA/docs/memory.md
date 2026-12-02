# Memoria del proyecto

> Claude lee este archivo al inicio de cada sesión y lo actualiza al terminar cada tarea
> o cuando el usuario toma una decisión. Las entradas nuevas van arriba en cada sección.
> Formato de fecha: AAAA-MM-DD.

## Estado actual
- Spec activo: 002-autenticacion-permisos
- Última tarea completada: T-004 · Implementar registro y inicio de sesión MVC
- Siguiente paso: Ejecutar T-005 · implementar cierre de sesión y recuperación de contraseña.

## Specs
| ID | Nombre | Estado | Tareas |
|----|--------|--------|--------|
| 001 | Base del proyecto | en curso | 10 |
| 002 | Autenticación y permisos | planificado | 9 |
| 003 | Gestión de tickets | pendiente | 0 |
| 004 | Asignación y estados | pendiente | 0 |
| 005 | Comentarios de tickets | pendiente | 0 |

## Decisiones
<!-- Respuestas del usuario a preguntas y elecciones de diseño. Una por entrada. -->
- 2026-11-26 · [spec 002] Alcance completo → registro, login, logout, recuperación, Identity, roles, permisos efectivos, Data Protection y semilla idempotente.
<!-- - AAAA-MM-DD · [spec 001] Pregunta → Decisión. Motivo. -->
- 2026-11-24 · [roadmap] Propósito del proyecto → aplicación web de tickets de soporte para centralizar solicitudes y su atención.
- 2026-11-24 · [roadmap] Tipos de usuario → solicitantes, agentes de soporte y administradores.
- 2026-11-24 · [roadmap] Primera versión → autenticación, creación y asignación de tickets, estados y comentarios.
- 2026-11-24 · [roadmap] Integraciones externas → ninguna en la primera versión.
- 2026-11-24 · [roadmap] Restricciones adicionales → ninguna adicional en la primera versión.
- 2026-11-24 · [spec 001] Alcance técnico inicial → crear proyectos base, Entity Framework Core y auditoría/borrado lógico.
- 2026-11-24 · [spec 001] Exclusiones técnicas → el spec 001 no incluye tickets, identidad de usuarios ni permisos; corresponden a specs posteriores.
- 2026-11-24 · [spec 001] Base de datos → SQL Server local de desarrollo mediante cadena configurada en appsettings y compatible con variables de entorno.
- 2026-11-24 · [rules] Nombre del proyecto → HelpDeskIA, en reemplazo de ComercioWeb.
- 2026-10-31 · [rules] Stack base → C# 14, .NET 10, aplicación web con ASP.NET Core, Bootstrap 5 en el frontend.
- 2026-10-31 · [rules] Arquitectura → patrón N capas.
- 2026-10-31 · [rules] Modelo de interfaz → ASP.NET Core MVC con vistas Razor.
- 2026-10-31 · [rules] Principios obligatorios → todo el código debe ser mantenible, idempotente y escalable (criterios concretos en rules.md §4).
- 2026-10-31 · [rules] Idioma de los nombres → mixto: el negocio en español y la mecánica técnica en inglés (tabla en rules.md §2.1). Se aplican las convenciones de mayúsculas estándar de C#.
- 2026-10-31 · [rules] Comentarios y mensajes de commit → en español.
- 2026-10-31 · [rules] Base de datos → SQL Server.
- 2026-10-31 · [rules] Acceso a datos → Entity Framework Core 10 con migraciones. El `DbContext` solo vive en la capa de datos, detrás de repositorios.
- 2026-10-31 · [rules] Nombre del proyecto → ComercioWeb.
- 2026-10-31 · [rules] Estructura de capas → Web, Negocio, Datos y Entidades. Las interfaces de repositorio viven en Negocio y las implementa Datos (rules.md §3).
- 2026-10-31 · [rules] Carpetas dentro de cada proyecto → organizadas por tipo (rules.md §3.4).
- 2026-10-31 · [rules] Framework de pruebas → xUnit.
- 2026-10-31 · [rules] Simulación en pruebas → NSubstitute.
- 2026-10-31 · [rules] Nombres en la base de datos → convención por defecto de EF Core: tablas en PascalCase plural y columnas iguales a las propiedades.
- 2026-10-31 · [rules] Claves primarias → `int` IDENTITY. Las URLs visibles usan un campo `UrlId` con un ULID; el `Id` interno no se expone. ULID con la librería `Ulid` de Cysharp, guardado como `CHAR(26)` con índice único y generado en la capa de negocio (rules.md §3.3).
- 2026-10-31 · [rules] Errores esperados → patrón Result propio en la capa de negocio. Las excepciones solo se usan para fallos inesperados, con un manejador global (rules.md §5.1).
- 2026-10-31 · [rules] Validación → Data Annotations en los ViewModels con validación en el cliente (jQuery Validation de la plantilla MVC) y reglas de negocio en los servicios mediante Result (rules.md §5.2).
- 2026-10-31 · [rules] Autenticación → ASP.NET Core Identity con cookies y vistas MVC propias.
- 2026-10-31 · [rules] Autorización → roles con permisos más permisos directos por usuario (se suman, sin denegar). Tablas propias `Permisos`, `RolPermisos` y `UsuarioPermisos`. Cada endpoint exige `[TienePermiso]` o `[AllowAnonymous]` explícito, todo está cerrado por defecto (rules.md §3.5).
- 2026-10-31 · [rules] Verificación de permisos en endpoints → doble: una prueba en el nuevo proyecto `HelpDeskIA.Web.Tests` y una comprobación al arrancar en `Program.cs`, ambas con la misma clase verificadora.
- 2026-10-31 · [rules] Aplicación de cambios de permisos → se actualiza el `SecurityStamp` de los usuarios afectados y la cookie se revalida cada 5 minutos (configurable).
- 2026-10-31 · [rules] `Usuario` y `Rol` → viven en Entidades y heredan de `IdentityUser<int>` e `IdentityRole<int>` (paquete `Microsoft.Extensions.Identity.Stores`).
- 2026-10-31 · [rules] Claves de Data Protection → en SQL Server mediante EF Core, para poder escalar a varias instancias.
- 2026-10-31 · [rules] Campos comunes → auditoría y borrado lógico mediante la clase base `EntidadAuditable`, un interceptor de EF Core y un filtro global. Fechas en UTC (rules.md §3.3).
- 2026-10-31 · [rules] Logs → solo `ILogger` nativo con mensajes estructurados (rules.md §5.3).
- 2026-10-31 · [rules] Versiones → la versión de SQL Server en producción aún no está definida; se usa el nivel de compatibilidad 160 (2022). xUnit v3 (paquete `xunit.v3`), Bootstrap 5.3.x y paquetes de Microsoft en 10.x.
- 2026-10-31 · [rules] Estilo de C# → nullable activado, advertencias como errores, namespaces de archivo, constructores primarios, clases sealed, métodos de máximo 30 líneas y 4 parámetros, llaves siempre (rules.md §5.4).

## Aprendizajes
<!-- Cosas descubiertas al implementar que conviene recordar: errores, trucos, limitaciones. -->
- 2026-11-25 · [T-001] El SDK instalado es .NET 11, pero los proyectos objetivo usan .NET 10 y el formato `.sln` se creó explícitamente.
- 2026-11-25 · [T-003] La aplicación MVC responde HTTP 200 en `/` después de reorganizarse bajo `src/HelpDeskIA.Web`; el puerto local configurado fue 5021.
- 2026-11-25 · [T-004] Se creó la clase abstracta `EntidadAuditable` con auditoría y borrado lógico; el valor predeterminado de `EstaEliminado` es `false`.
- 2026-11-25 · [T-005] Se expusieron `AddNegocio()` y `AddDatos(IConfiguration)` y se invocaron en `Program.cs`; el `DbContext` queda para T-006.
- 2026-11-25 · [T-006] Se agregó EF Core SQL Server 10.0.15, `HelpDeskIADbContext` y `UseCompatibilityLevel(160);` la cadena usa integración Windows y puede sobrescribirse con `ConnectionStrings__HelpDeskIA`.
- 2026-11-25 · [T-007] Se implementó `AuditoriaInterceptor` para altas y modificaciones sin dependencias externas; Windows Application Control bloquea la ejecución local de los DLL generados, incluso fuera de OneDrive, por lo que la verificación continúa con build y format.
- 2026-11-26 · [T-008] Se convirtió `Remove` en modificación lógica, se establecen `EstaEliminado=true`, `FechaEliminacion` UTC y `FechaModificacion` UTC, y se agregó un filtro global dinámico para todas las entidades derivadas de `EntidadAuditable`.
- 2026-11-26 · [T-009] Se configuraron Microsoft.EntityFrameworkCore.Design en Datos y Web y se creó manualmente una migración inicial vacía con snapshot reproducible. `dotnet build` y `dotnet format --verify-no-changes` pasan. `dotnet-ef` requiere que Windows Application Control permita cargar los ensamblados del proyecto.
- 2026-11-26 · [Login] Se creó `/Cuenta/Login` con correo, contraseña, sesión persistente y estilos Bootstrap responsivos. `/` redirige al login. La autenticación real permanece pendiente hasta implementar la spec 002.
- 2026-11-26 · [T-004] Se conectaron registro e inicio de sesión con ASP.NET Core Identity, el rol Solicitante y `Result`. La aplicación compila, pero no puede arrancar hasta que SQL Server local esté disponible en `localhost` y el bloqueo de Windows permita cargar los ensamblados.


## Pendientes y dudas abiertas
<!-- Preguntas que quedaron sin resolver o deuda técnica detectada. -->
- Definir la versión de SQL Server en producción y, si es posterior a 2022, subir el nivel de compatibilidad en rules.md.

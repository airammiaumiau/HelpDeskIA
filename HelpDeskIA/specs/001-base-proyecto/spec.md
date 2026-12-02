# Spec 001: Base del proyecto

- Estado: en curso
- Depende de: ninguno

## 1. Objetivo
Preparar la estructura técnica de HelpDeskIA en capas, crear la aplicación MVC base y establecer los fundamentos necesarios para desarrollar el sistema de tickets de soporte.

## 2. Alcance
### Incluye
- Crear la solución con los proyectos Web, Negocio, Datos y Entidades, además de los proyectos de pruebas definidos en `rules.md`.
- Configurar referencias entre proyectos exactamente como permite `rules.md`.
- Crear métodos de registro `AddNegocio()` y `AddDatos(configuration)` e invocarlos desde `Program.cs`.
- Configurar SQL Server local mediante `appsettings.json` y variables de entorno, con `UseCompatibilityLevel(160)`.
- Configurar el `DbContext`, las migraciones EF Core, el interceptor de auditoría y el filtro global de borrado lógico.
- Configurar `EntidadAuditable` y las convenciones base de nombres e identificadores públicos.
- Configurar compilación con nulabilidad habilitada y advertencias como errores.

### No incluye
- Funcionalidad de tickets, creación o consulta de solicitudes.
- Usuarios, registro, inicio de sesión y permisos; quedan para el spec 002.
- Asignación, estados o comentarios; quedan para los specs 004 y 005.

## 3. Usuarios y roles
- No hay usuarios finales interactuando con este spec; el alcance es técnico.
- Administrador técnico: puede configurar la cadena de base de datos y ejecutar migraciones.

## 4. Requisitos funcionales
- **RF-1** La solución debe separar presentación, negocio, datos y entidades en proyectos independientes.
- **RF-2** El proyecto Web debe iniciar una aplicación ASP.NET Core MVC sin depender directamente de EF Core fuera de `Program.cs`.
- **RF-3** Datos debe exponer el registro de servicios y el `DbContext` detrás de las interfaces permitidas.
- **RF-4** El sistema debe registrar una migración inicial reproducible que cree la estructura técnica base.
- **RF-5** Las entidades auditables deben heredar de `EntidadAuditable` y recibir auditoría mediante interceptor.
- **RF-6** Las operaciones de borrado sobre entidades auditables deben transformarse en borrado lógico.
- **RF-7** Las consultas de entidades auditables deben excluir automáticamente registros con `EstaEliminado` activo.

## 5. Requisitos no funcionales
- **RNF-1** La solución debe compilar sin errores ni advertencias nuevas.
- **RNF-2** La configuración de SQL Server no debe contener secretos ni credenciales en el código fuente.
- **RNF-3** Todas las operaciones de base de datos deben ser asíncronas y aceptar `CancellationToken`.
- **RNF-4** El proyecto debe aplicar las convenciones de nombres, archivos y capas de `rules.md`.

## 6. Modelo de datos
| Entidad | Campo | Tipo | Reglas |
|---------|-------|------|--------|
| EntidadAuditable | FechaCreacion | DateTime | UTC, obligatoria |
| EntidadAuditable | CreadoPorId | int? | Opcional |
| EntidadAuditable | FechaModificacion | DateTime? | UTC cuando exista |
| EntidadAuditable | ModificadoPorId | int? | Opcional |
| EntidadAuditable | EstaEliminado | bool | Obligatorio, valor inicial false |
| EntidadAuditable | FechaEliminacion | DateTime? | UTC cuando exista |

## 7. Interfaces
- `GET /` → muestra la página MVC inicial sin ejecutar lógica de negocio ni acceso directo a datos.
- Registro de dependencias `AddNegocio()` → disponible para registrar servicios e interfaces del proyecto Negocio.
- Registro de dependencias `AddDatos(configuration)` → disponible para registrar `DbContext`, interceptores y repositorios.
- Migraciones EF Core → pueden ejecutarse con el CLI de .NET en el proyecto de datos.

## 8. Criterios de aceptación
- **CA-1** Dado que se restaura la solución, cuando se ejecuta `dotnet build`, entonces todos los proyectos compilan sin errores ni advertencias nuevas.
- **CA-2** Dado que se inicia la aplicación con una configuración SQL Server válida, cuando la aplicación termina de arrancar, entonces el `DbContext` queda registrado y la conexión puede resolverse.
- **CA-3** Dado que una entidad auditable se guarda por primera vez, cuando el interceptor procesa la operación, entonces establece los campos de auditoría en UTC.
- **CA-4** Dado que una entidad auditable se elimina, cuando EF Core ejecuta la operación, entonces el registro queda marcado como eliminado y no se elimina físicamente.
- **CA-5** Dado un registro eliminado, cuando se consulta una entidad auditable, entonces el filtro global excluye el registro.
- **CA-6** Dada una ejecución repetida de migraciones pendientes, cuando se aplica nuevamente, entonces no se produce un error ni duplicación.

## 9. Casos límite y errores
- Si falta la cadena de SQL Server, la aplicación debe fallar al iniciar con una configuración explícita y no con valores ocultos.
- Si una migración falla, EF Core debe devolver el error a la consola sin ocultarlo ni modificar la aplicación.
- Si `Remove` se ejecuta sobre una entidad ya eliminada, no debe producir un error ni cambiar su resultado.

## 10. Preguntas abiertas
- Ninguna.

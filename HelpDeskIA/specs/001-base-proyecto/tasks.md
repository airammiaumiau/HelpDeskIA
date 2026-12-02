# Tareas · Spec 001: Base del proyecto

Generado: 2026-11-25 · Total: 10 tareas

## T-001 · Crear la solución y los proyectos base
- Estado: [x] hecha
- Cubre: RF-1, RNF-1, RNF-4, CA-1
- Depende de: ninguna
- Archivos: `HelpDeskIA.sln` (crear), `src/HelpDeskIA.Web/HelpDeskIA.Web.csproj` (crear), `src/HelpDeskIA.Negocio/HelpDeskIA.Negocio.csproj` (crear), `src/HelpDeskIA.Datos/HelpDeskIA.Datos.csproj` (crear), `src/HelpDeskIA.Entidades/HelpDeskIA.Entidades.csproj` (crear), `tests/HelpDeskIA.Negocio.Tests/HelpDeskIA.Negocio.Tests.csproj` (crear), `tests/HelpDeskIA.Web.Tests/HelpDeskIA.Web.Tests.csproj` (crear)
- Descripción: Crear la solución `HelpDeskIA.sln` y separar la aplicación MVC existente en los cuatro proyectos permitidos más los dos proyectos de pruebas definidos por `rules.md`. Preservar el comportamiento inicial de la página MVC al reorganizar los archivos.
- Hecho cuando:
  - [x] La solución contiene exactamente los seis proyectos esperados.
  - [x] Los proyectos usan `net10.0` y nulabilidad habilitada.
  - [x] Tests de CA-1 pasan: la solución compila sin errores ni advertencias.

## T-002 · Configurar las referencias entre capas
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RNF-4
- Depende de: T-001
- Archivos: todos los archivos `.csproj` de los proyectos (editar)
- Descripción: Aplicar únicamente las referencias de proyectos permitidas en `docs/rules.md`: Entidades sin dependencias, Negocio→Entidades, Datos→Negocio y Entidades, Web→Negocio, Entidades y Datos solo para composición, Negocio.Tests→Negocio y Entidades, Web.Tests→Web, Negocio y Entidades.
- Hecho cuando:
  - [x] No existen referencias cruzadas fuera del listado permitido.
  - [x] Web no referencia EF Core fuera de `Program.cs`.
  - [x] La solución compila sin advertencias nuevas.

## T-003 · Mover la aplicación MVC base y configurar compilación estricta
- Estado: [x] hecha
- Cubre: RF-2, RNF-1, RNF-4, CA-1
- Depende de: T-001, T-002
- Archivos: `src/HelpDeskIA.Web/Program.cs` (mover/crear), `src/HelpDeskIA.Web/Controllers/HomeController.cs` (mover), `src/HelpDeskIA.Web/Views/**` (mover), `src/HelpDeskIA.Web/wwwroot/**` (mover), `src/HelpDeskIA.Web/appsettings*.json` (mover/crear), `.editorconfig` (editar/crear)
- Descripción: Completar la reorganización de la plantilla MVC dentro de `HelpDeskIA.Web`, mantener la página inicial funcional y activar anulabilidad y advertencias como errores para todos los proyectos.
- Hecho cuando:
  - [x] `GET /` responde la página MVC inicial con HTTP 200.
  - [x] El proyecto Web no contiene lógica de negocio ni acceso directo a datos fuera de la composición en `Program.cs`.
  - [x] `dotnet build` no produce errores ni advertencias nuevas.

## T-004 · Crear EntidadAuditable y convenciones de entidades
- Estado: [x] hecha
- Cubre: RF-5, RNF-4, CA-3
- Depende de: T-001
- Archivos: `src/HelpDeskIA.Entidades/Common/EntidadAuditable.cs` (crear)
- Descripción: Crear `EntidadAuditable` con las propiedades comunes de auditoría y borrado lógico, tipos anulables adecuados y claves públicas internas según las convenciones base del proyecto.
- Hecho cuando:
  - [x] Existe `EntidadAuditable` en la carpeta indicada.
  - [x] Incluye fechas UTC, identificadores de usuario, `EstaEliminado` y `FechaEliminacion`.
  - [x] `EstaEliminado` inicializa en `false`.

## T-005 · Registrar Negocio y configurar el punto de integración de Datos
- Estado: [x] hecha
- Cubre: RF-3, RNF-4, CA-2
- Depende de: T-002, T-003
- Archivos: `src/HelpDeskIA.Negocio/DependencyInjection.cs` (crear), `src/HelpDeskIA.Datos/DependencyInjection.cs` (crear), `src/HelpDeskIA.Web/Program.cs` (editar)
- Descripción: Crear las extensiones `AddNegocio()` y `AddDatos(configuration)`, invocarlas desde `Program.cs` y mantener el registro de ASP.NET MVC independiente de tipos EF Core fuera del flujo de composición principal.
- Hecho cuando:
  - [x] Ambos métodos de extensión están disponibles y registrados.
  - [x] Web ejecuta el registro de Negocio y Datos al arrancar.
  - [x] El punto de registro queda preparado; el `DbContext` se configurará en T-006.

## T-006 · Configurar SQL Server y el DbContext
- Estado: [x] hecha
- Cubre: RF-3, RF-4, RNF-2, RNF-3, CA-2, CA-6
- Depende de: T-004, T-005
- Archivos: `src/HelpDeskIA.Datos/Context/HelpDeskIADbContext.cs` (crear), `src/HelpDeskIA.Datos/DependencyInjection.cs` (editar), `src/HelpDeskIA.Web/appsettings.json` (editar), `src/HelpDeskIA.Web/appsettings.Development.json` (editar)
- Descripción: Configurar EF Core 10 para SQL Server con la clave de conexión desde configuración y `UseCompatibilityLevel(160)`, sin secretos en el código fuente. Hacer que las operaciones de datos previstas acepten `CancellationToken`.
- Hecho cuando:
  - [x] Falta una cadena obliga a fallar con configuración explícita al arrancar.
  - [x] La cadena puede sobrescribirse mediante variables de entorno.
  - [x] El `DbContext` resuelve sin credenciales escritas en el repositorio.

## T-007 · Implementar el interceptor de auditoría
- Estado: [x] hecha
- Cubre: RF-5, RNF-3, CA-3
- Depende de: T-004, T-006
- Archivos: `src/HelpDeskIA.Datos/Interceptors/AuditoriaInterceptor.cs` (crear), `src/HelpDeskIA.Datos/Context/HelpDeskIADbContext.cs` (editar), `src/HelpDeskIA.Datos/DependencyInjection.cs` (editar)
- Descripción: Registrar un interceptor EF Core que rellene `FechaCreacion`, `CreadoPorId`, `FechaModificacion` y `ModificadoPorId` en UTC al guardar entidades auditables, reutilizando el usuario actual cuando esté disponible.
- Hecho cuando:
  - [x] Las altas establecen auditoría de creación en UTC.
  - [x] Las modificaciones establecen auditoría de modificación en UTC.
  - [x] Las operaciones son asíncronas y aceptan `CancellationToken` donde corresponda.

## T-008 · Implementar borrado lógico y filtro global
- Estado: [x] hecha
- Cubre: RF-6, RF-7, RNF-3, CA-4, CA-5
- Depende de: T-004, T-006, T-007
- Archivos: `src/HelpDeskIA.Datos/Context/HelpDeskIADbContext.cs` (editar), `src/HelpDeskIA.Datos/Interceptors/AuditoriaInterceptor.cs` (editar)
- Descripción: Transformar `Remove` sobre entidades auditables en borrado lógico y aplicar filtros globales `HasQueryFilter` que excluyan registros con `EstaEliminado=true`, incluso para entidades derivadas de `EntidadAuditable`.
- Hecho cuando:
  - [x] Eliminar una entidad no genera `DELETE` físico.
  - [x] Se establecen `EstaEliminado=true` y `FechaEliminacion` UTC.
  - [x] Las consultas normales excluyen registros eliminados.

## T-009 · Crear y registrar la migración inicial reproducible
- Estado: [x] hecha
- Cubre: RF-4, RNF-3, CA-6
- Depende de: T-006, T-007, T-008
- Archivos: `src/HelpDeskIA.Datos/Migrations/**` (crear), `src/HelpDeskIA.Datos/HelpDeskIA.Datos.csproj` (editar)
- Descripción: Crear la primera migración reproducible con la estructura técnica base necesaria para el `DbContext`, sin crear entidades funcionales ajenas a este spec. Configurar las herramientas EF Core permitidas en Datos/Web.
- Hecho cuando:
  - [x] La migración puede generarse desde el CLI de .NET cuando el entorno permite cargar los ensamblados.
  - [x] Aplicarla una o varias veces no duplica ni causa errores, al ser una migración vacía inicial.
  - [x] Un fallo de migración se muestra en consola sin ocultarlo.

## T-010 · Añadir pruebas de infraestructura y verificar criterios de aceptación
- Estado: [ ] pendiente
- Cubre: RF-1, RF-2, RF-3, RF-4, RF-5, RF-6, RF-7, RNF-1, RNF-2, RNF-3, RNF-4, CA-1 a CA-6
- Depende de: T-001 a T-009
- Archivos: `tests/HelpDeskIA.Negocio.Tests/**` (crear), `tests/HelpDeskIA.Web.Tests/**` (crear)
- Descripción: Incorporar las pruebas mínimas con xUnit v3 y NSubstitute para verificar compilación de la solución, resolución de registros, configuración obligatoria, auditoría, borrado lógico, filtro global y repetición de migraciones. Mantener las pruebas dentro de los límites de las capas permitidas.
- Hecho cuando:
  - [ ] Todas las pruebas CA-1 a CA-6 tienen al menos una prueba verificable.
  - [ ] `dotnet build` finaliza sin errores ni advertencias nuevas.
  - [ ] Las pruebas aprobadas pueden ejecutarse con el SDK de .NET 10.

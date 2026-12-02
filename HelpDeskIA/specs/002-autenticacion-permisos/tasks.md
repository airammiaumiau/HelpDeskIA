# Tareas · Spec 002: Autenticación y permisos

Generado: 2026-11-26 · Total: 9 tareas

## T-001 · Crear modelo de identidad y permisos
- Estado: [x] hecha
- Cubre: RF-1, RF-4, RF-10, RNF-1, RNF-4, CA-10
- Depende de: 001-base-proyecto
- Archivos: `src/HelpDeskIA.Entidades/Usuario.cs` (crear), `src/HelpDeskIA.Entidades/Rol.cs` (crear), `src/HelpDeskIA.Entidades/Permiso.cs` (crear), `src/HelpDeskIA.Entidades/RolPermiso.cs` (crear), `src/HelpDeskIA.Entidades/UsuarioPermiso.cs` (crear), `src/HelpDeskIA.Datos/Configurations/**` (crear), `src/HelpDeskIA.Datos/Context/HelpDeskIADbContext.cs` (editar)
- Descripción: Crear las entidades Identity y las relaciones de permisos con claves int, UrlId y campos de auditoría según las convenciones de rules.md. Configurar tablas, índices únicos, relaciones y el borrado lógico heredado.
- Hecho cuando:
  - [x] Usuario y Rol heredan de las clases base aprobadas de Identity.
  - [x] Permisos y relaciones tienen claves compuestas únicas.
  - [x] UrlId se configura como CHAR(26) con índice único.

## T-002 · Registrar Identity, cookies y Data Protection
- Estado: [x] hecha
- Cubre: RF-2, RF-9, RNF-2, RNF-6, RNF-8, CA-2, CA-9
- Depende de: T-001
- Archivos: `src/HelpDeskIA.Datos/DependencyInjection.cs` (editar), `src/HelpDeskIA.Web/Program.cs` (editar), `src/HelpDeskIA.Web/appsettings.json` (editar)
- Descripción: Configurar Identity con Usuario y Rol en EF Core, cookies propias, revalidación de seguridad configurable y persistencia de Data Protection en SQL Server mediante los paquetes aprobados.
- Hecho cuando:
  - [x] Identity, roles y cookies quedan registrados al arrancar.
  - [x] La revalidación usa el intervalo configurable de 5 minutos.
  - [x] Data Protection usa la clave `HelpDeskIA` persistida en SQL Server.

## T-003 · Crear la semilla idempotente de roles y permisos
- Estado: [x] hecha
- Cubre: RF-4, RF-5, RNF-7, RNF-8, CA-8
- Depende de: T-001, T-002
- Archivos: `src/HelpDeskIA.Datos/Seed/IdentidadSeeder.cs` (crear), `src/HelpDeskIA.Datos/DependencyInjection.cs` (editar), `src/HelpDeskIA.Datos/Context/HelpDeskIADbContext.cs` (editar)
- Descripción: Crear el catálogo en código y sincronizar roles y permisos sin duplicar registros ni borrar asignaciones existentes.
- Hecho cuando:
  - [x] Solicitante, Agente y Administrador existen después de arrancar.
  - [x] Las descripciones de permisos se actualizan sin duplicar asignaciones.
  - [x] Ejecutar la semilla varias veces produce el mismo resultado.

## T-004 · Implementar registro y inicio de sesión MVC
- Estado: [x] hecha
- Cubre: RF-1, RF-2, RNF-2, RNF-7, CA-1, CA-2
- Depende de: T-002, T-003
- Archivos: `src/HelpDeskIA.Entidades/` (usar), `src/HelpDeskIA.Negocio/Interfaces/Services/ICuentaService.cs` (crear), `src/HelpDeskIA.Negocio/Services/CuentaService.cs` (crear), `src/HelpDeskIA.Datos/Repositories/UsuarioRepository.cs` (crear), `src/HelpDeskIA.Web/Controllers/CuentaController.cs` (editar), `src/HelpDeskIA.Web/Models/**` (crear), `src/HelpDeskIA.Web/Views/Cuenta/**` (crear)
- Descripción: Reemplazar el login visual por un flujo real de registro e inicio de sesión con Data Annotations, Result, SignInManager y antifalsificación.
- Hecho cuando:
  - [x] Un correo nuevo crea el usuario y le asigna el rol Solicitante.
  - [x] Las credenciales válidas crean la cookie y las inválidas muestran un error esperado.
  - [x] El servidor valida todos los datos antes de llamar a Identity.

## T-005 · Implementar cierre de sesión y recuperación de contraseña
- Estado: [ ] pendiente
- Cubre: RF-3, RF-2, RNF-2, RNF-7, CA-3, CA-4
- Depende de: T-004
- Archivos: `src/HelpDeskIA.Web/Controllers/CuentaController.cs` (editar), `src/HelpDeskIA.Web/Models/**` (crear), `src/HelpDeskIA.Web/Views/Cuenta/**` (crear), `src/HelpDeskIA.Negocio/Interfaces/Services/ICuentaService.cs` (editar)
- Descripción: Completar Logout y el flujo propio de recuperación sin revelar si un correo existe y sin exponer detalles técnicos.
- Hecho cuando:
  - [ ] Logout invalida la cookie y redirige al login.
  - [ ] Recuperación responde igual para cuentas existentes e inexistentes.
  - [ ] El restablecimiento usa las APIs aprobadas de Identity.

## T-006 · Implementar permisos efectivos y resolución de claims
- Estado: [ ] pendiente
- Cubre: RF-6, RF-7, RNF-5, RNF-8, CA-5, CA-6
- Depende de: T-003
- Archivos: `src/HelpDeskIA.Negocio/Interfaces/Services/IPermisoService.cs` (crear), `src/HelpDeskIA.Negocio/Services/PermisoService.cs` (crear), `src/HelpDeskIA.Datos/Repositories/PermisoRepository.cs` (crear), `src/HelpDeskIA.Web/Security/**` (crear), `src/HelpDeskIA.Web/Program.cs` (editar)
- Descripción: Resolver la unión de permisos de roles y permisos directos, cargar claims al iniciar sesión y actualizar SecurityStamp al cambiar asignaciones.
- Hecho cuando:
  - [ ] Los permisos efectivos no contienen duplicados.
  - [ ] El usuario recibe claims de permiso vigentes.
  - [ ] Los cambios actualizan los usuarios afectados sin denegaciones explícitas.

## T-007 · Implementar autorización dinámica y cierre por defecto
- Estado: [ ] pendiente
- Cubre: RF-8, RNF-5, RNF-7, CA-7
- Depende de: T-006
- Archivos: `src/HelpDeskIA.Web/Security/TienePermisoAttribute.cs` (crear), `src/HelpDeskIA.Web/Security/**` (crear), `src/HelpDeskIA.Web/Program.cs` (editar), `src/HelpDeskIA.Web/Controllers/HomeController.cs` (editar), `src/HelpDeskIA.Web/Controllers/CuentaController.cs` (editar)
- Descripción: Crear atributo, requirement, handler y proveedor dinámico para permisos; configurar FallbackPolicy y marcar explícitamente las acciones permitidas.
- Hecho cuando:
  - [ ] Una acción sin permiso o AllowAnonymous queda protegida y es detectada.
  - [ ] El atributo exige el permiso indicado.
  - [ ] Login, registro y recuperación quedan marcadas como públicas.

## T-008 · Crear migración y semilla de identidad
- Estado: [ ] pendiente
- Cubre: RF-1, RF-4, RF-5, RF-9, RF-10, CA-8, CA-9
- Depende de: T-001, T-002, T-003
- Archivos: `src/HelpDeskIA.Datos/Migrations/**` (crear), `src/HelpDeskIA.Datos/Configurations/**` (crear)
- Descripción: Registrar una migración reproducible para Identity, permisos, relaciones y Data Protection, manteniendo las operaciones idempotentes.
- Hecho cuando:
  - [ ] La migración puede generarse desde el CLI con el entorno disponible.
  - [ ] Aplicarla varias veces no duplica estructuras ni datos.
  - [ ] Un fallo de migración se conserva visible en consola.

## T-009 · Añadir pruebas de autenticación y permisos
- Estado: [ ] pendiente
- Cubre: RF-1 a RF-10, RNF-1 a RNF-8, CA-1 a CA-10
- Depende de: T-004 a T-008
- Archivos: `tests/HelpDeskIA.Web.Tests/Security/**` (crear), `tests/HelpDeskIA.Web.Tests/Controllers/**` (crear), `tests/HelpDeskIA.Negocio.Tests/Services/**` (crear)
- Descripción: Incorporar pruebas con xUnit v3 y NSubstitute para registro, login, logout, recuperación, permisos efectivos, SecurityStamp, cierre por defecto y semilla.
- Hecho cuando:
  - [ ] Todos los criterios CA-1 a CA-10 tienen al menos una prueba verificable.
  - [ ] `dotnet build`, `dotnet test` y `dotnet format --verify-no-changes` finalizan sin errores ni advertencias nuevas.

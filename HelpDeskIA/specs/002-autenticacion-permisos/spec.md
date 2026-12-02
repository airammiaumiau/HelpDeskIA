# Spec 002: Autenticación y permisos

- Estado: en curso
- Depende de: 001-base-proyecto

## 1. Objetivo
Permitir que solicitantes, agentes y administradores ingresen al sistema mediante ASP.NET Core Identity y reciban únicamente las capacidades asociadas a sus roles y permisos directos.

## 2. Alcance
### Incluye
- Entidades `Usuario` y `Rol` basadas en Identity, con `UrlId` y campos comunes de auditoría.
- Tablas propias `Permisos`, `RolPermisos` y `UsuarioPermisos`.
- Registro de solicitantes, inicio de sesión con cookies y cierre de sesión.
- Recuperación de contraseña mediante flujo propio de MVC.
- Catálogo de permisos y asignación efectiva por unión de roles y permisos directos.
- Política dinámica de autorización y cierre por defecto de todos los endpoints.
- Verificación de cobertura de permisos en pruebas y al arrancar.
- Claves de Data Protection persistidas en SQL Server.
- Semilla idempotente de roles y permisos.

### No incluye
- Creación o consulta de tickets.
- Asignación de tickets, cambios de estado y comentarios.
- Integraciones externas de correo real; el desarrollo puede registrar el enlace sin enviarlo.
- Administración gráfica avanzada de usuarios y roles más allá de las interfaces necesarias para autenticación y permisos.

## 3. Usuarios y roles
- **Solicitante:** se registra, inicia sesión y podrá abrir y consultar sus solicitudes en specs posteriores.
- **Agente:** atiende solicitudes de acuerdo con sus permisos asignados.
- **Administrador:** administra usuarios, roles y permisos dentro del alcance posterior habilitado.

## 4. Requisitos funcionales
- **RF-1** El sistema debe registrar solicitantes con correo único y contraseña mediante ASP.NET Core Identity.
- **RF-2** El sistema debe permitir inicio y cierre de sesión mediante cookies revalidadas y protegidas.
- **RF-3** El sistema debe permitir recuperar una contraseña mediante un flujo propio MVC.
- **RF-4** El sistema debe mantener los roles `Solicitante`, `Agente` y `Administrador` como registros idempotentes.
- **RF-5** El sistema debe sincronizar idempotentemente el catálogo de permisos desde código hacia la base de datos.
- **RF-6** Los permisos efectivos deben ser la unión de permisos de roles y permisos directos del usuario.
- **RF-7** Los cambios de permisos deben actualizar el `SecurityStamp` de los usuarios afectados.
- **RF-8** Cada acción MVC debe declarar `[TienePermiso]` o `[AllowAnonymous]` explícitamente.
- **RF-9** Las claves de Data Protection deben persistirse en SQL Server con el nombre de aplicación `HelpDeskIA`.
- **RF-10** Las entidades de Identity deben incluir `UrlId`, auditoría y datos necesarios para recuperación de cuenta.

## 5. Requisitos no funcionales
- **RNF-1** Se usarán los paquetes aprobados y las dependencias de proyecto indicadas en `rules.md`.
- **RNF-2** Las contraseñas se gestionarán únicamente por Identity; nunca se almacenarán ni registrarán en texto plano.
- **RNF-3** Todas las operaciones de base de datos y de Identity asíncronas aceptarán `CancellationToken` cuando la API lo permita.
- **RNF-4** Los nombres, carpetas, tablas y columnas seguirán las convenciones de `rules.md`.
- **RNF-5** Las vistas ocultarán controles según permisos, sin reemplazar la autorización real del controlador.
- **RNF-6** La cookie se revalidará cada 5 minutos, valor configurable en `appsettings.json`.
- **RNF-7** Los errores esperados se devolverán mediante `Result` o `ModelState`; las excepciones inesperadas llegarán al manejador global.
- **RNF-8** Las consultas e operaciones serán asíncronas y no conservarán estado de negocio en memoria entre peticiones.

## 6. Modelo de datos
| Entidad | Campo | Tipo | Reglas |
|---------|-------|------|--------|
| Usuario | Id | int | Clave de Identity e identidad interna. |
| Usuario | UrlId | string/ULID | CHAR(26), único, nunca expuesto como `Id`. |
| Usuario | Email | string | Único en Identity y obligatorio. |
| Usuario | FechaCreacion | DateTime | UTC, obligatoria. |
| Usuario | CreadoPorId | int? | Opcional. |
| Usuario | FechaModificacion | DateTime? | UTC cuando exista. |
| Usuario | ModificadoPorId | int? | Opcional. |
| Usuario | EstaEliminado | bool | Obligatorio, valor inicial false. |
| Usuario | FechaEliminacion | DateTime? | UTC cuando exista. |
| Rol | Id | int | Clave de Identity. |
| Rol | UrlId | string/ULID | CHAR(26), único. |
| Permiso | Nombre | string | Único, formato `Modulo.Accion`. |
| Permiso | Descripcion | string | Texto visible en español. |
| Permiso | Modulo | string | Grupo funcional. |
| RolPermiso | RolId, PermisoId | int | Clave compuesta única. |
| UsuarioPermiso | UsuarioId, PermisoId | int | Clave compuesta única. |

## 7. Interfaces
- `GET /Cuenta/Registro` → muestra el formulario de registro.
- `POST /Cuenta/Registro` → crea el solicitante y aplica el rol correspondiente.
- `GET /Cuenta/Login` → muestra el formulario de inicio de sesión.
- `POST /Cuenta/Login` → valida las credenciales y inicia la cookie Identity.
- `POST /Cuenta/Logout` → cierra la sesión.
- `GET /Cuenta/RecuperarContrasena` → muestra el formulario de recuperación.
- `POST /Cuenta/RecuperarContrasena` → procesa la solicitud sin revelar si el correo existe.
- Registro de autenticación → `AddIdentity`, cookies, roles y Data Protection en Datos/Program.
- Servicios de usuario/permisos → interfaces en Negocio e implementaciones en Datos.

## 8. Criterios de aceptación
- **CA-1** Dado un correo nuevo y datos válidos, el registro crea un `Usuario`, le asigna el rol `Solicitante` y inicia una sesión válida.
- **CA-2** Dado un usuario registrado, un inicio de sesión con credenciales válidas crea una cookie y el usuario con credenciales inválidas recibe un error esperado.
- **CA-3** Dado un usuario autenticado, cerrar sesión invalida la cookie y devuelve al login.
- **CA-4** Dada una solicitud de recuperación, el sistema responde igual para correos existentes y inexistentes y no expone datos personales.
- **CA-5** Dado un usuario con rol y permisos directos, los permisos efectivos contienen la unión sin duplicados.
- **CA-6** Dado un cambio de permisos de rol o directos, los `SecurityStamp` de los usuarios afectados cambian y la cookie se revalida.
- **CA-7** Dada una acción MVC sin `[TienePermiso]` ni `[AllowAnonymous]`, las pruebas y el arranque deben detectarla.
- **CA-8** Dada una ejecución repetida de la semilla, no se duplican roles ni permisos ni se eliminan asignaciones existentes.
- **CA-9** Dada una petición por una instancia, las claves de Data Protection siguen disponibles desde SQL Server.
- **CA-10** Dado un usuario eliminado, las consultas normales excluyen sus registros según el filtro global heredado.

## 9. Casos límite y errores
- Un correo repetido produce un error esperado y no crea duplicados.
- Una contraseña débil produce validación antes y durante Identity.
- Un usuario bloqueado o sin correo confirmado no puede iniciar sesión conforme a la política configurada.
- Cambiar permisos no elimina otras asignaciones ni agrega permisos denegados.
- No existe denegación explícita: todo permiso efectivo es una suma.
- Un endpoint protegido no permite acceso anónimo ni acceso con permisos insuficientes.
- El detalle técnico de errores inesperados no se muestra al usuario.

## 10. Preguntas abiertas
- Ninguna. El alcance de registro, recuperación, roles y permisos queda definido por las decisiones existentes en `docs/rules.md` y `docs/memory.md`.

# Spec 003: Gestión de tickets

- Estado: terminado
- Depende de: 002-autenticacion-permisos

## 1. Objetivo
Permitir a los solicitantes crear tickets y consultar su estado, y a los agentes y administradores visualizar los tickets mediante listados paginados.

## 2. Alcance
### Incluye
- Creación de tickets por solicitantes y administradores con título, descripción y fecha de creación UTC.
- Consulta paginada de los tickets propios, con validación de propiedad también en el detalle.
- Administración exclusiva para el rol Administrador en la página My Ticket.
- Edición administrativa de prioridad, fecha de creación, fecha límite y administrador asignado.
- Eliminación lógica de tickets.

### No incluye
- Estados y comentarios de tickets, asignación a agentes ni notificaciones.
- Edición de título o descripción después de crear un ticket.

## 3. Usuarios y roles
- **Solicitante:** crea tickets y consulta únicamente los tickets de su cuenta.
- **Administrador:** crea tickets propios y consulta todos los tickets en My Ticket, actualiza sus campos administrativos y los elimina.
- Los roles se verifican en el servidor; ocultar enlaces no sustituye la autorización de las acciones.

## 4. Requisitos funcionales
- **RF-1** Un solicitante o administrador autenticado puede crear un ticket con título y descripción obligatorios.
- **RF-2** El sistema asigna al ticket un `UrlId` público único y registra su creador y fecha UTC.
- **RF-3** Un solicitante solo puede listar y consultar sus propios tickets; un intento de consultar el ticket de otra cuenta devuelve no encontrado.
- **RF-4** Solo el rol Administrador puede acceder a My Ticket y consultar todos los tickets.
- **RF-5** Un administrador puede editar prioridad, fecha de creación, fecha límite y administrador asignado.
- **RF-6** Un administrador puede eliminar tickets mediante borrado lógico.
- **RF-7** El registro público asigna a las cuentas el rol `Solicitante`.

## 5. Requisitos no funcionales
- **RNF-1** Las listas se paginan en base de datos; cada página contiene como máximo 25 registros.
- **RNF-2** Las acciones que modifican datos usan POST y validación antifalsificación.
- **RNF-3** Los identificadores internos `Id` no se exponen en rutas ni formularios; se usa `UrlId`.
- **RNF-4** Las operaciones de acceso a datos son asíncronas y reciben cancelación.
- **RNF-5** Las vistas usan ViewModels y no exponen entidades de persistencia.

## 6. Modelo de datos
| Entidad | Campo | Tipo | Reglas |
|---------|-------|------|--------|
| Ticket | Id | int | Clave interna autoincremental; no se expone. |
| Ticket | UrlId | ULID | CHAR(26), único, se utiliza en rutas. |
| Ticket | Titulo | string | Obligatorio, máximo 200 caracteres. |
| Ticket | Descripcion | string | Obligatoria, máximo 4000 caracteres. |
| Ticket | FechaCreacion | DateTime | UTC; asignada al crear y editable por administradores. |
| Ticket | Prioridad | PrioridadTicket | Baja, Media, Alta o Urgente; inicia en Media. |
| Ticket | FechaLimite | DateTime? | UTC, editable por administradores. |
| Ticket | UsuarioId | int | Propietario solicitante del ticket. |
| Ticket | AdministradorAsignadoId | int? | Administrador asignado, opcional. |
| Ticket | Auditoría y borrado lógico | EntidadAuditable | Incluye `EstaEliminado` y fechas/usuarios de auditoría. |

## 7. Interfaces
- `GET /Tickets` → lista paginada de tickets propios del solicitante.
- `GET /Tickets/Crear` y `POST /Tickets/Crear` → muestra y crea un ticket.
- `GET /Tickets/Detalle/{urlId}` → consulta un ticket propio.
- `GET /MyTicket` → lista paginada de todos los tickets; solo Administrador.
- `GET /MyTicket/Editar/{urlId}` y `POST /MyTicket/Editar/{urlId}` → edita campos administrativos.
- `POST /MyTicket/Eliminar/{urlId}` → elimina lógicamente un ticket.
- La navegación presenta Mis tickets a solicitantes y My Ticket a administradores.

## 8. Criterios de aceptación
- **CA-1** Un solicitante o administrador autenticado crea un ticket propio; el solicitante lo ve en Mis tickets y el administrador en My Ticket.
- **CA-2** Un segundo solicitante no puede consultar el detalle del ticket ajeno.
- **CA-3** Un solicitante no puede acceder a My Ticket ni a sus acciones.
- **CA-4** Un administrador puede ver todos los tickets y actualizar prioridad, fechas y administrador asignado.
- **CA-5** Un administrador puede eliminar un ticket; este deja de aparecer en las consultas normales y queda marcado como eliminado.
- **CA-6** Las listas permiten navegar páginas y no cargan toda la tabla.

## 9. Casos límite y errores
- Un `UrlId` inexistente o perteneciente a otra cuenta se responde como no encontrado.
- Valores vacíos o fuera de longitud para título/descripción no crean tickets.
- Prioridades inválidas y asignaciones a cuentas que no sean administradores se rechazan.
- Eliminar repetidamente un ticket no produce error ni lo restaura.

## 10. Preguntas abiertas
- Ninguna para este alcance. Estados, comentarios, trabajo de agentes y notificaciones se definen en specs posteriores.

# HelpDeskIA

Aplicación web de mesa de ayuda implementada con .NET 10 (`net10.0`), ASP.NET Core MVC y vistas Razor. La solución usa una arquitectura por capas:

- **Web:** autenticación, vistas y navegación MVC; registro público de solicitantes, perfil según rol, cierre de sesión y flujos de tickets.
- **Negocio:** servicios e interfaces para cuentas y tickets.
- **Datos:** Entity Framework Core 10, SQL Server, ASP.NET Core Identity, auditoría, borrado lógico y migraciones.
- **Entidades:** usuarios, roles, permisos y tickets.

## Funciones actuales

- Inicio de sesión y registro de cuentas con rol `Solicitante`.
- Perfil que muestra la cuenta y distingue el modo administrador del modo usuario.
- Solicitantes y administradores pueden crear tickets; cada cuenta consulta sus propios tickets desde su área.
- Administradores usan **My Ticket** para listar todos los tickets, crearlos, modificar prioridad/fechas, asignar un administrador y eliminar lógicamente.
- Autorización en el servidor por rol; los listados de tickets son paginados.

## Iniciar con HTTPS desde Visual Studio

1. Abre `HelpDeskIA.slnx` o `HelpDeskIA.sln`.
2. En el Explorador de soluciones, haz clic derecho en **HelpDeskIA.Web** y elige **Establecer como proyecto de inicio**.
3. En el selector de perfil junto al botón verde ▶, selecciona **https** (perfil `Project` definido en `src/HelpDeskIA.Web/Properties/launchSettings.json`).
4. Pulsa ▶ para iniciar y ■ para detener. El perfil abre `https://localhost:7272` y también escucha en HTTP `http://localhost:5021` para redirección a HTTPS.

Si el navegador advierte que el certificado local no es confiable, ejecuta una vez `dotnet dev-certs https --trust` y acepta la confirmación de Windows.

## Ejecutar desde terminal

Desde la carpeta del proyecto:

```powershell
cd C:\Arepos\HelpDeskIA
dotnet run --project .\src\HelpDeskIA.Web\HelpDeskIA.Web.csproj --launch-profile https
```

Detén el proceso con **Ctrl+C**. Para depurar desde Visual Studio y usar su botón ▶/■, selecciona el perfil `https` como se indica arriba.

## Base de datos

La aplicación requiere SQL Server. La cadena local de desarrollo está en `src/HelpDeskIA.Web/appsettings.Development.json`; cámbiala para que apunte a tu instancia. Para aplicar migraciones:

```powershell
dotnet ef database update --project .\src\HelpDeskIA.Datos\HelpDeskIA.Datos.csproj --startup-project .\src\HelpDeskIA.Web\HelpDeskIA.Web.csproj --context HelpDeskIADbContext
```

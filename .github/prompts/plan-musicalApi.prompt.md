## Plan: Implementar autenticación básica y EF Core

TL;DR - Añadiré EF Core con MySQL, crearé un `DbContext` y entidad `User`, implementaré autenticación HTTP Basic con un handler ligero que valide credenciales en la BD (contraseñas hasheadas con BCrypt), y protegeré los endpoints seleccionados.

**Steps**
1. Añadir paquetes NuGet: `Pomelo.EntityFrameworkCore.MySql`, `Microsoft.EntityFrameworkCore.Design`, `Microsoft.EntityFrameworkCore.Tools`, `BCrypt.Net-Next`.
2. Actualizar `appsettings.json`: agregar `ConnectionStrings:DefaultConnection` para MySQL.
3. Crear entidad `User` (Models/User.cs) con campos: `Id`, `Username`, `PasswordHash`, `DisplayName`, `Roles` (opcional).
4. Crear `Data/AppDbContext.cs` con `DbSet<User>` y configuración MySQL.
5. Registrar servicios en `Program.cs`: `builder.Services.AddDbContext<AppDbContext>(...)` y configurar conexión desde `appsettings.json`.
6. Implementar servicio `IUserService`/`UserService` para buscar usuarios y validar contraseñas (usar BCrypt.Verify).
7. Implementar `BasicAuthenticationHandler` como `AuthenticationHandler<AuthenticationSchemeOptions>` que parsea `Authorization: Basic ...`, valida con `IUserService` y construye `ClaimsPrincipal`.
8. Registrar autenticación: `builder.Services.AddAuthentication("Basic").AddScheme<...>("Basic", options => { });` y `builder.Services.AddAuthorization()`.
9. Proteger endpoints: en los mapas de endpoints, aplicar `.RequireAuthorization()` solo a los endpoints seleccionados (o usar `[AllowAnonymous]`/`[Authorize]` si hubiera controladores).
10. Migraciones y seed: crear migración inicial (`dotnet ef migrations add Initial`), aplicar `dotnet ef database update`, y agregar seeding para crear un usuario admin con contraseña hasheada.
11. Pruebas: probar con `curl` usando Basic auth en endpoints protegidos y sin auth en no protegidos.

**Relevant files**
- `MusicalApi/Program.cs` — modificar para registrar DbContext, autenticación, autorización y proteger rutas.
- `MusicalApi/MusicalApi.csproj` — añadir referencias a paquetes NuGet.
- `MusicalApi/appsettings.json` — añadir `ConnectionStrings:DefaultConnection`.
- `MusicalApi/Models/User.cs` — nueva entidad.
- `MusicalApi/Data/AppDbContext.cs` — nuevo DbContext.
- `MusicalApi/Services/UserService.cs` — servicio para validación de credenciales.
- `MusicalApi/Services/BasicAuthenticationHandler.cs` — handler de autenticación.

**Verification**
1. `dotnet restore` y `dotnet build` sin errores.
2. Ejecutar migraciones: `dotnet ef migrations add Initial` → `dotnet ef database update` (BD MySQL accesible).
3. Crear un usuario seed y verificar `BCrypt.Verify` contra la contraseña clara.
4. Llamar con `curl -u user:pass http://localhost:5007/todos` a un endpoint protegido y comprobar `200 OK` cuando las credenciales son válidas y `401` cuando no lo son.

**Decisions / Assumptions**
- Motor de BD: MySQL (respuesta del usuario). Usaremos `Pomelo.EntityFrameworkCore.MySql`.
- Validación de contraseñas: contraseñas hasheadas con BCrypt (más seguro que almacenar en claro).
- No usaremos ASP.NET Core Identity completo: elegimos un handler Basic custom por ser más ligero para una API pequeña.
- Autenticación aplicada solo a endpoints seleccionados (respuesta del usuario: "ciertos").

**Further Considerations**
1. Producción: usar TLS y almacenar la cadena de conexión en secretos o variables de entorno.
2. Si se requieren funcionalidades de gestión de usuarios (registro, recuperación), considerar migrar a Identity.
3. Limitar intentos de login y añadir logging/monitoring para seguridad.

**Preguntas abiertas (respondidas ya)**
- Motor BD: MySQL.
- Alcance: endpoints específicos.
- Método usuarios: usuarios en BD con contraseñas hasheadas.

Si confirmas, preparo la lista exacta de cambios y empiezo la implementación.

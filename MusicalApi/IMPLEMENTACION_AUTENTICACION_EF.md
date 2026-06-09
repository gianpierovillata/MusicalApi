# Implementación: Autenticación Basic + Entity Framework (MySQL)

Resumen: Añadir EF Core con MySQL, crear `DbContext` y entidad `User`, implementar autenticación HTTP Basic con un handler que valide credenciales en la BD (contraseñas hasheadas con BCrypt), y proteger los endpoints seleccionados.

## Pasos detallados

1. Añadir paquetes NuGet (en la carpeta del proyecto):

```bash
dotnet add package Pomelo.EntityFrameworkCore.MySql
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package BCrypt.Net-Next
```

2. Agregar cadena de conexión en `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "server=localhost;port=3306;database=musicalapi;user=root;password=YourPassword;"
}
```

3. Crear entidad `User` (`Models/User.cs`):

```csharp
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public string? DisplayName { get; set; }
    public string? Roles { get; set; }
}
```

4. Crear `AppDbContext` (`Data/AppDbContext.cs`):

```csharp
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    public DbSet<User> Users => Set<User>();
}
```

5. Registrar DbContext en `Program.cs`:

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 33))));
```

6. Implementar servicio de usuarios (`IUserService` / `UserService`) que busque por `Username` y valide contraseñas con BCrypt:

```csharp
var isValid = BCrypt.Net.BCrypt.Verify(plainPassword, user.PasswordHash);
```

7. Implementar `BasicAuthenticationHandler` (hereda `AuthenticationHandler<AuthenticationSchemeOptions>`):
- Leer header `Authorization`.
- Verificar esquema `Basic`, decodificar Base64 `username:password`.
- Llamar a `IUserService` para validar.
- Si válido, crear `ClaimsPrincipal` y devolver `AuthenticateResult.Success`.

8. Registrar autenticación y autorización en `Program.cs`:

```csharp
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddAuthentication("Basic")
    .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("Basic", null);
builder.Services.AddAuthorization();
app.UseAuthentication();
app.UseAuthorization();
```

9. Proteger endpoints (grupo `/todos` o endpoints individuales):

```csharp
var todosApi = app.MapGroup("/todos").RequireAuthorization();
```

10. Migraciones y seed:

```bash
dotnet ef migrations add Initial
dotnet ef database update
```

Agregar seeding para crear un usuario admin con contraseña hasheada:

```csharp
var hash = BCrypt.Net.BCrypt.HashPassword("AdminPassword");
new User { Username = "admin", PasswordHash = hash, DisplayName = "Admin" }
```

11. Pruebas:

```bash
curl -u admin:AdminPassword http://localhost:5007/todos
```

12. Consideraciones de seguridad:
- Forzar HTTPS/TLS.
- Guardar la cadena de conexión en secretos o variables de entorno.
- Implementar bloqueo por intentos y logging.
- Para funcionalidades avanzadas, considerar ASP.NET Core Identity.

---

Si quieres, puedo generar los archivos de plantilla (`User`, `AppDbContext`, `UserService`, `BasicAuthenticationHandler`) en el repo ahora. ¿Deseas que los cree?"
# Guía de Ejecución — API PUI

## Requisitos previos

| Requisito | Versión mínima |
|---|---|
| .NET SDK | 10.0 |
| SQL Server | 2022 |
| dotnet-ef (herramienta global) | 10.x |

Verificar instalaciones:

```bash
dotnet --version
dotnet ef --version
```

---

## 1. Clonar / ubicar el proyecto

El código fuente debe estar en:

```
<ruta_base>/API PUI/src/
```

---

## 2. Configurar `appsettings.json`

Archivo: `src/PUI.API/appsettings.json`

Reemplazar los valores marcados con `REEMPLAZAR_CON_*`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PUI_DB;User Id=sa;Password=<TU_PASSWORD>;TrustServerCertificate=True;"
  },
  "Jwt": {
    "SecretKey": "<CLAVE_DE_AL_MENOS_32_CARACTERES>",
    "Issuer": "PUI-Institucion",
    "Audience": "PUI",
    "ExpirationMinutes": "60"
  },
  "Biometricos": {
    "ClaveAes256Base64": "<32_BYTES_CODIFICADOS_EN_BASE64>"
  },
  "PUI": {
    "BaseUrl": "https://<URL_REAL_DE_LA_PUI>",
    "InstitucionId": "<RFC_MAS_HOMOCLAVE>",
    "Clave": "<CLAVE_ASIGNADA_POR_PUI>"
  }
}
```

### Generar una clave AES-256 en base64 (PowerShell):

```powershell
[Convert]::ToBase64String((1..32 | ForEach-Object { Get-Random -Maximum 256 }))
```

### Generar una clave JWT segura (PowerShell):

```powershell
[Convert]::ToBase64String([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
```

---

## 3. Compilar la solución

```bash
cd "src"
dotnet build
```

Resultado esperado:

```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

---

## 4. Aplicar migraciones a la base de datos

> La aplicación aplica las migraciones automáticamente al iniciar. También puedes aplicarlas manualmente:

```bash
cd "src"
dotnet ef database update \
  --project PUI.Infrastructure/PUI.Infrastructure.csproj \
  --startup-project PUI.API/PUI.API.csproj
```

Esto crea la base de datos `PUI_DB` con las tablas:

- `CredencialesPUI`
- `ReportesBusqueda`
- `CoincidenciasNotificadas`
- `BitacoraAuditoria`
- `__EFMigrationsHistory`

---

## 5. Insertar el primer usuario administrador

Conectarse a SQL Server y ejecutar contra la base `PUI_DB`:

```sql
INSERT INTO CredencialesPUI (Usuario, ClaveHash, Activo, FechaCreacion)
VALUES (
    'admin',
    '$2a$11$bLZNQL/BVXGSD0Yg8Kiv9e4Wwh2Y9Awtg5uYkvQ.tDHgp0edK.yf6',
    1,
    GETUTCDATE()
);
```

> El hash corresponde a la clave configurada durante el setup inicial.
> Para generar un hash de otra clave, ver sección 8.

---

## 6. Ejecutar la API

```bash
cd "src"
dotnet run --project PUI.API/PUI.API.csproj
```

La API quedará disponible en:

| Perfil | URL |
|---|---|
| HTTP | `http://localhost:5082` |
| HTTPS | `https://localhost:7071` |

---

## 7. Verificar que la API responde

```bash
curl -X POST http://localhost:5082/login \
  -H "Content-Type: application/json" \
  -d '{"usuario":"admin","clave":"AB$#%1105nm"}'
```

Respuesta esperada (`200 OK`):

```json
{
  "token": "eyJhbGci..."
}
```

---

## 8. Generar hash BCrypt para nuevas claves

Cuando necesites insertar un usuario con una clave distinta, genera el hash con este proyecto temporal:

```bash
dotnet new console -o /tmp/HashGen
cd /tmp/HashGen
dotnet add package BCrypt.Net-Next --version 4.0.3
```

Editar `Program.cs`:

```csharp
var hash = BCrypt.Net.BCrypt.HashPassword("TU_CLAVE_AQUI");
Console.WriteLine(hash);
```

Ejecutar:

```bash
dotnet run
```

Copiar el hash resultante y usarlo en el `INSERT` de la sección 5.

---

## 9. Crear usuarios adicionales vía API

Una vez autenticado con el token JWT, puedes crear más usuarios sin tocar la base de datos directamente:

```bash
curl -X POST http://localhost:5082/usuarios \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer <TOKEN>" \
  -d '{"usuario":"nuevo_usuario","clave":"ClaveSegura123"}'
```

---

## 10. Estructura de carpetas del proyecto

```
API PUI/
├── doc/                          # Manual técnico PUI (PDF)
└── src/
    ├── PUI.slnx                  # Solución
    ├── PUI.API/                  # Capa de presentación (controladores, configuración)
    │   ├── Controllers/
    │   ├── appsettings.json
    │   └── Program.cs
    ├── PUI.Application/          # Capa de aplicación (DTOs, servicios, interfaces)
    │   ├── DTOs/Requests/
    │   ├── Interfaces/
    │   └── Services/
    ├── PUI.Domain/               # Capa de dominio (entidades, interfaces de repositorio)
    │   ├── Entities/
    │   ├── Enums/
    │   └── Interfaces/
    └── PUI.Infrastructure/       # Capa de infraestructura (EF Core, repositorios, HTTP)
        ├── Http/
        ├── Migrations/
        ├── Persistence/
        ├── Repositories/
        └── Services/
```

---

## Comandos de referencia rápida

| Acción | Comando |
|---|---|
| Compilar | `dotnet build` |
| Ejecutar | `dotnet run --project PUI.API/PUI.API.csproj` |
| Nueva migración | `dotnet ef migrations add <Nombre> --project PUI.Infrastructure/PUI.Infrastructure.csproj --startup-project PUI.API/PUI.API.csproj` |
| Aplicar migraciones | `dotnet ef database update --project PUI.Infrastructure/PUI.Infrastructure.csproj --startup-project PUI.API/PUI.API.csproj` |
| Revertir última migración | `dotnet ef migrations remove --project PUI.Infrastructure/PUI.Infrastructure.csproj --startup-project PUI.API/PUI.API.csproj` |

# Documentación de la API PUI

## Información general

| Propiedad | Valor |
|---|---|
| Base URL (desarrollo) | `http://localhost:5082` |
| Base URL (HTTPS desarrollo) | `https://localhost:7071` |
| Formato de datos | `application/json` (UTF-8) |
| Autenticación | JWT Bearer |
| Protocolo mínimo | TLS 1.2 |

---

## Autenticación

La API usa **JWT Bearer**. Para acceder a los endpoints protegidos:

1. Llamar a `POST /login` para obtener el token.
2. Incluir el token en el header de todas las demás peticiones:

```
Authorization: Bearer <token>
```

El token tiene vigencia de **60 minutos**. Se rechaza sin tolerancia de reloj (`ClockSkew = 0`).

---

## Cabeceras de seguridad

Todas las respuestas incluyen los siguientes headers:

| Header | Valor |
|---|---|
| `Strict-Transport-Security` | `max-age=31536000; includeSubDomains` |
| `X-Content-Type-Options` | `nosniff` |
| `X-Frame-Options` | `DENY` |
| `Content-Security-Policy` | `default-src 'none'` |
| `Referrer-Policy` | `no-referrer` |

---

## Rate Limiting

| Regla | Límite |
|---|---|
| Todos los endpoints | 60 req / minuto por IP |
| `POST /login` | 10 req / minuto por IP |

Cuando se supera el límite: `429 Too Many Requests`.

---

## Respuestas de error estándar

### 400 Bad Request — Validación fallida

```json
{
  "errores": [
    "'campo': El campo es requerido.",
    "'curp': La CURP debe tener exactamente 18 caracteres alfanuméricos en mayúsculas."
  ]
}
```

### 401 Unauthorized

```json
{ "error": "Credenciales inválidas." }
```

### 404 Not Found

```json
{ "error": "Reporte no encontrado." }
```

### 409 Conflict

```json
{ "error": "El usuario 'nombre' ya existe." }
```

---

## Endpoints

---

### POST /login

Autentica un usuario y devuelve un JWT.

**Autenticación requerida:** No

**Body:**

```json
{
  "usuario": "admin",
  "clave": "TuClave123"
}
```

| Campo | Tipo | Requerido | Longitud |
|---|---|---|---|
| `usuario` | string | Sí | 1–50 |
| `clave` | string | Sí | 1–100 |

**Respuesta exitosa — 200 OK:**

```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Respuestas de error:**

| Código | Descripción |
|---|---|
| 400 | Campos faltantes o inválidos |
| 401 | Usuario no existe o clave incorrecta |

---

### POST /activar-reporte

La PUI notifica un nuevo reporte de persona desaparecida. Inicia el proceso de búsqueda.

**Autenticación requerida:** Sí (Bearer)

**Body:**

```json
{
  "id": "FUB-550e8400-e29b-41d4-a716-446655440000",
  "curp": "GOCA850101HDFRRR01",
  "nombre": "Juan",
  "primer_apellido": "García",
  "segundo_apellido": "López",
  "fecha_nacimiento": "1985-01-01",
  "fecha_desaparicion": "2024-03-15",
  "lugar_nacimiento": "CIUDAD DE MEXICO",
  "sexo_asignado": "H",
  "telefono": "+525512345678",
  "correo": "contacto@ejemplo.mx",
  "direccion": "Av. Insurgentes Sur 1234",
  "calle": "Insurgentes Sur",
  "numero": "1234",
  "colonia": "Del Valle",
  "codigo_postal": "03100",
  "municipio_o_alcaldia": "Benito Juárez",
  "entidad_federativa": "Ciudad de México"
}
```

| Campo | Tipo | Requerido | Longitud / Formato |
|---|---|---|---|
| `id` | string | Sí | 36–75 chars (FUB-UUID4) |
| `curp` | string | Sí | Exactamente 18, `^[A-Z0-9]{18}$` |
| `nombre` | string | No | máx 50 |
| `primer_apellido` | string | No | máx 50 |
| `segundo_apellido` | string | No | máx 50 |
| `fecha_nacimiento` | string | No | `YYYY-MM-DD` |
| `fecha_desaparicion` | string | No | `YYYY-MM-DD` |
| `lugar_nacimiento` | string | Sí | máx 20 |
| `sexo_asignado` | string | No | `H`, `M` o `X` |
| `telefono` | string | No | máx 15, `^\+?\d{0,15}$` |
| `correo` | string | No | máx 50 |
| `direccion` | string | No | máx 500 |
| `calle` | string | No | máx 50 |
| `numero` | string | No | máx 20 |
| `colonia` | string | No | máx 50 |
| `codigo_postal` | string | No | 5 dígitos |
| `municipio_o_alcaldia` | string | No | máx 100 |
| `entidad_federativa` | string | No | máx 40 |

**Respuesta exitosa — 200 OK:**

```json
{
  "message": "La solicitud de activación del reporte de búsqueda se recibió correctamente."
}
```

**Comportamiento:** Si el `id` ya existe en la base de datos, la operación es idempotente y devuelve `200 OK` sin duplicar el registro.

**Respuestas de error:**

| Código | Descripción |
|---|---|
| 400 | Campos requeridos faltantes o inválidos |
| 401 | Token JWT ausente o inválido |

---

### POST /activar-reporte-prueba

Mismo comportamiento que `/activar-reporte` pero en **modo de prueba**. No genera búsquedas reales. Solo valida conectividad y autenticación. Registra en bitácora de auditoría.

**Autenticación requerida:** Sí (Bearer)

**Body:** Igual que `POST /activar-reporte`

**Respuesta exitosa — 200 OK:**

```json
{
  "message": "La solicitud de activación del reporte de prueba se recibió correctamente."
}
```

---

### POST /desactivar-reporte

La PUI notifica que la persona fue localizada. Detiene el proceso de búsqueda.

**Autenticación requerida:** Sí (Bearer)

**Body:**

```json
{
  "id": "FUB-550e8400-e29b-41d4-a716-446655440000"
}
```

| Campo | Tipo | Requerido | Longitud |
|---|---|---|---|
| `id` | string | Sí | 36–75 chars |

**Respuesta exitosa — 200 OK:**

```json
{
  "message": "Reporte desactivado correctamente."
}
```

**Respuestas de error:**

| Código | Descripción |
|---|---|
| 400 | Campo `id` faltante o inválido |
| 401 | Token JWT ausente o inválido |
| 404 | Reporte no encontrado |

---

### GET /usuarios

Lista todos los usuarios registrados (activos e inactivos).

**Autenticación requerida:** Sí (Bearer)

**Respuesta exitosa — 200 OK:**

```json
[
  {
    "id": 1,
    "usuario": "admin",
    "activo": true,
    "fechaCreacion": "2026-04-13T04:15:00Z",
    "fechaModificacion": null
  }
]
```

---

### POST /usuarios

Crea un nuevo usuario. La clave se almacena como hash BCrypt.

**Autenticación requerida:** Sí (Bearer)

**Body:**

```json
{
  "usuario": "nuevo_usuario",
  "clave": "ClaveSegura123"
}
```

| Campo | Tipo | Requerido | Longitud |
|---|---|---|---|
| `usuario` | string | Sí | 1–50 |
| `clave` | string | Sí | 8–100 |

**Respuesta exitosa — 201 Created:**

```json
{
  "id": 2,
  "usuario": "nuevo_usuario",
  "activo": true,
  "fechaCreacion": "2026-04-13T04:20:00Z"
}
```

**Respuestas de error:**

| Código | Descripción |
|---|---|
| 400 | Campos faltantes o inválidos |
| 401 | Token JWT ausente o inválido |
| 409 | El nombre de usuario ya existe |

---

### DELETE /usuarios/{id}

Desactiva un usuario (soft delete — no se elimina de la base de datos).

**Autenticación requerida:** Sí (Bearer)

**Parámetro de ruta:**

| Parámetro | Tipo | Descripción |
|---|---|---|
| `id` | int | ID del usuario a desactivar |

**Respuesta exitosa — 200 OK:**

```json
{
  "message": "Usuario desactivado correctamente."
}
```

**Respuestas de error:**

| Código | Descripción |
|---|---|
| 401 | Token JWT ausente o inválido |
| 404 | Usuario no encontrado |

---

## Endpoints salientes (consumidos por esta API hacia la PUI)

Estos endpoints **no son expuestos por esta API** — son llamados por `PuiClientService` hacia la plataforma PUI externa.

---

### POST /login (→ PUI)

Obtiene el token JWT de la PUI para consumir sus endpoints.

**Body enviado:**

```json
{
  "institucion_id": "<RFC_HOMOCLAVE>",
  "clave": "<CLAVE_PUI>"
}
```

El token se cachea internamente y se renueva automáticamente al llegar al 80% de su vigencia (48 minutos de 60).

---

### POST /notificar-coincidencia (→ PUI)

Notifica a la PUI cuando se encuentra una coincidencia biométrica.

**Body enviado:**

```json
{
  "id": "FUB-550e8400-e29b-41d4-a716-446655440000",
  "institucion_id": "GOCA850101XXX",
  "curp": "GOCA850101HDFRRR01",
  "nombre_completo": {
    "nombre": "Juan",
    "primer_apellido": "García",
    "segundo_apellido": "López"
  },
  "fecha_nacimiento": "1985-01-01",
  "lugar_nacimiento": "CIUDAD DE MEXICO",
  "sexo_asignado": "H",
  "telefono": "+525512345678",
  "correo": "contacto@ejemplo.mx",
  "domicilio": {
    "calle": "Insurgentes Sur",
    "numero": "1234",
    "colonia": "Del Valle",
    "codigo_postal": "03100",
    "municipio_o_alcaldia": "Benito Juárez",
    "entidad_federativa": "Ciudad de México"
  },
  "fotos": ["<base64_aes256_foto1>"],
  "formato_fotos": "JPEG",
  "huellas": {
    "rone": "<base64_aes256>",
    "rtwo": "<base64_aes256>",
    "rthree": null,
    "rfour": null,
    "rfive": null,
    "lone": "<base64_aes256>",
    "ltwo": null,
    "lthree": null,
    "lfour": null,
    "lfive": null,
    "rpalm": null,
    "lpalm": null
  },
  "formato_huellas": "WSQ",
  "fase_busqueda": "1",
  "tipo_evento": null,
  "fecha_evento": null,
  "descripcion_lugar_evento": null,
  "direccion_evento": null
}
```

> **Nota biométricos:** Las fotos y huellas se cifran con **AES-256-GCM** antes de enviarse. Formato del cifrado: `[nonce 12 bytes][tag 16 bytes][ciphertext]` codificado en base64.
>
> - Fotos: resolución mínima 300 ppi, máx 240 KB
> - Huellas: resolución mínima 500 ppi, escala de grises 8 bits
> - Etiquetas de huellas (Anexo 4): `rone, rtwo, rthree, rfour, rfive, lone, ltwo, lthree, lfour, lfive, rpalm, lpalm`

**Campos exclusivos de Fase 2 y 3:**

| Campo | Descripción |
|---|---|
| `tipo_evento` | Tipo de evento donde se localizó a la persona |
| `fecha_evento` | Fecha del evento (`YYYY-MM-DD`) |
| `descripcion_lugar_evento` | Descripción del lugar |
| `direccion_evento` | Objeto domicilio del lugar del evento |

---

### POST /busqueda-finalizada (→ PUI)

Notifica a la PUI que se completó la búsqueda histórica (Fase 2).

**Body enviado:**

```json
{
  "id": "FUB-550e8400-e29b-41d4-a716-446655440000",
  "institucion_id": "GOCA850101XXX"
}
```

---

### GET /reportes (→ PUI)

Consulta los reportes activos disponibles en la PUI.

**Sin body.** Devuelve JSON con la lista de reportes activos.

---

## Modelo de base de datos

### CredencialesPUI

| Columna | Tipo SQL | Descripción |
|---|---|---|
| `Id` | `int` IDENTITY PK | Identificador |
| `Usuario` | `varchar(50)` UNIQUE | Nombre de usuario |
| `ClaveHash` | `nvarchar(100)` | Hash BCrypt de la clave |
| `Activo` | `bit` DEFAULT 1 | Estado del usuario |
| `FechaCreacion` | `datetime2` | Fecha de creación |
| `FechaModificacion` | `datetime2` NULL | Última modificación |

### ReportesBusqueda

| Columna | Tipo SQL | Descripción |
|---|---|---|
| `Id` | `varchar(75)` PK | FUB-UUID4 del reporte |
| `Curp` | `varchar(18)` IX | CURP de la persona |
| `Nombre` | `nvarchar(50)` NULL | Nombre |
| `PrimerApellido` | `nvarchar(50)` NULL | Primer apellido |
| `SegundoApellido` | `nvarchar(50)` NULL | Segundo apellido |
| `FechaNacimiento` | `varchar(10)` NULL | `YYYY-MM-DD` |
| `FechaDesaparicion` | `varchar(10)` NULL | `YYYY-MM-DD` |
| `LugarNacimiento` | `nvarchar(20)` | Estado de nacimiento |
| `SexoAsignado` | `varchar(1)` NULL | H, M o X |
| `Telefono` | `varchar(15)` NULL | Teléfono |
| `Correo` | `varchar(50)` NULL | Correo electrónico |
| `Direccion` | `nvarchar(500)` NULL | Dirección completa |
| `Calle` | `nvarchar(50)` NULL | Calle |
| `Numero` | `nvarchar(20)` NULL | Número exterior/interior |
| `Colonia` | `nvarchar(50)` NULL | Colonia |
| `CodigoPostal` | `varchar(5)` NULL | CP (5 dígitos) |
| `MunicipioOAlcaldia` | `nvarchar(100)` NULL | Municipio o alcaldía |
| `EntidadFederativa` | `nvarchar(40)` NULL | Estado |
| `Estado` | `int` IX | 1=Activo, 2=Desactivado |
| `FechaRecepcion` | `datetime2` | Fecha de recepción |
| `FechaDesactivacion` | `datetime2` NULL | Fecha de desactivación |

### CoincidenciasNotificadas

| Columna | Tipo SQL | Descripción |
|---|---|---|
| `Id` | `int` IDENTITY PK | Identificador |
| `ReporteBusquedaId` | `varchar(75)` FK | Reporte asociado (Cascade) |
| `FaseBusqueda` | `int` IX | 1=Básica, 2=Histórica, 3=Continua |
| `TipoEvento` | `nvarchar(500)` NULL | Fase 2/3 |
| `FechaEvento` | `varchar(10)` NULL | Fase 2/3, `YYYY-MM-DD` |
| `DescripcionLugarEvento` | `nvarchar(500)` NULL | Fase 2/3 |
| `DireccionEvento` | `nvarchar(500)` NULL | Fase 2/3 |
| `NotificadaExitosamente` | `bit` | Resultado del envío a PUI |
| `CodigoRespuestaPUI` | `int` NULL | HTTP status de la respuesta PUI |
| `FechaNotificacion` | `datetime2` | Fecha del envío |

### BitacoraAuditoria

| Columna | Tipo SQL | Descripción |
|---|---|---|
| `Id` | `bigint` IDENTITY PK | Identificador |
| `Endpoint` | `varchar(200)` IX | Ruta del endpoint |
| `MetodoHttp` | `varchar(10)` | GET, POST, etc. |
| `IpOrigen` | `varchar(45)` NULL | IP del cliente (IPv4/IPv6) |
| `ReporteBusquedaId` | `varchar(75)` NULL FK | Reporte asociado (Restrict) |
| `CuerpoSolicitud` | `nvarchar(max)` NULL | Body de la petición (sin biométricos) |
| `CodigoRespuesta` | `int` | HTTP status de la respuesta |
| `Direccion` | `varchar(10)` | `Entrante` o `Saliente` |
| `FechaHora` | `datetime2` IX | Fecha y hora UTC |

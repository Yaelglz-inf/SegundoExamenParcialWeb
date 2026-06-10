# Sistema de Administración y Venta de Boletos para Eventos

## 📋 Descripción del Proyecto

Sistema completo para administrar y vender boletos para conciertos, conferencias y espectáculos. Implementa Clean Architecture con .NET 10, incluye autenticación JWT, búsqueda avanzada de eventos y dashboard de ventas.

## 🏗️ Arquitectura

```
MiApp.Domain/              → Entidades y interfaces de negocio
├── Entities/
│   ├── User.cs
│   ├── Event.cs
│   ├── TicketZone.cs
│   └── TicketPurchase.cs
├── Enums/
│   ├── Role.cs (Admin, Reader)
│   └── EventStatus.cs (Active, Cancelled)
└── Interfaces/
    ├── IUserRepository
    ├── IEventRepository
    ├── ITicketZoneRepository
    └── ITicketPurchaseRepository

MiApp.Application/         → Lógica de negocio (Use Cases)
├── Features/
│   ├── Auth/
│   │   └── Commands/Login/
│   ├── Events/
│   │   ├── Commands/ (Create, Edit, Cancel)
│   │   └── Queries/ (GetAll, GetById, Search)
│   ├── TicketZones/
│   │   ├── Commands/ (Add, Edit)
│   │   └── Queries/ (GetZonesByEvent)
│   ├── TicketPurchases/
│   │   ├── Commands/ (BuyTicket)
│   │   └── Queries/ (GetUserPurchases)
│   └── Reports/
│       └── Queries/ (GetSalesDashboard)
├── Services/
│   └── ApiHttpClientService.cs (para consumir APIs externas)
└── Behaviors/
    └── ValidationBehavior.cs (con FluentValidation)

MiApp.Infrastructure/      → Persistencia e implementaciones
├── Persistence/
│   ├── AppDbContext.cs
│   ├── DbSeeder.cs
│   └── Repositories/
│       ├── UserRepository
│       ├── EventRepository
│       ├── TicketZoneRepository
│       └── TicketPurchaseRepository
└── Services/
    ├── JwtTokenService.cs
    └── BcryptPasswordHasher.cs

MiApp.API/                 → API REST Controllers
├── Controllers/
│   ├── AuthController.cs
│   ├── EventsController.cs
│   ├── TicketZonesController.cs
│   ├── TicketPurchasesController.cs
│   ├── AdminController.cs
│   ├── ReaderController.cs
│   └── ReportsController.cs
└── endpoints.http          → Ejemplos de requests (REST Client)
```

## 🔐 Roles y Permisos

### Admin
- ✅ Crear, editar y cancelar eventos
- ✅ Crear y editar zonas de tickets
- ✅ Ver dashboard de ventas
- ✅ Ver todas las compras de todos los usuarios

### Reader
- ✅ Ver eventos públicos
- ✅ Buscar eventos con filtros
- ✅ Comprar tickets
- ✅ Ver mis compras de tickets

### Public (sin autenticación)
- ✅ Ver eventos activos
- ✅ Buscar eventos
- ✅ Ver detalles de evento y zonas

## 📚 Entidades

### User
```csharp
- Id: int (PK)
- Name: string
- Email: string (unique)
- PasswordHash: string
- Role: enum (Admin, Reader)
- CreatedAt: DateTime
```

### Event
```csharp
- Id: int (PK)
- Name: string
- Description: string
- EventDate: DateTime
- Location: string
- Status: enum (Active, Cancelled)
- CreatedBy: int (FK User)
- CreatedAt, UpdatedAt: DateTime
```

### TicketZone
```csharp
- Id: int (PK)
- EventId: int (FK Event)
- Name: string (e.g., "VIP", "General")
- Price: decimal
- TotalCapacity: int
- AvailableTickets: int
- CreatedAt, UpdatedAt: DateTime
```

### TicketPurchase
```csharp
- Id: int (PK)
- EventId: int (FK Event)
- TicketZoneId: int (FK TicketZone)
- UserId: int (FK User)
- Quantity: int
- UnitPrice: decimal
- TotalPrice: decimal (UnitPrice * Quantity)
- PurchaseDate: DateTime
```

## 🔗 API Endpoints

### Autenticación
```
POST /api/auth/login
```

### Eventos (Público)
```
GET /api/events                           # Obtener todos
GET /api/events/{eventId}                # Obtener uno
GET /api/events/search?searchTerm=...    # Buscar y filtrar
```

### Eventos (Admin)
```
POST /api/events                         # Crear
PUT /api/events/{eventId}                # Editar
DELETE /api/events/{eventId}             # Cancelar
```

### Zonas de Tickets (Admin)
```
GET /api/ticketzones/event/{eventId}    # Obtener zonas
POST /api/ticketzones                    # Crear zona
PUT /api/ticketzones/{zoneId}            # Editar zona
```

### Compra de Tickets
```
POST /api/ticketpurchases/buy           # Comprar tickets
GET /api/ticketpurchases/my-purchases   # Mis compras
```

### Reportes (Admin)
```
GET /api/reports/sales-dashboard         # Dashboard de ventas
GET /api/reports/my-tickets              # Mis tickets
```

## 💾 Base de Datos

### Configuración (appsettings.json)
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=database.db"
  },
  "Jwt": {
    "Key": "tu-clave-secreta-muy-larga-con-minimo-32-caracteres",
    "Issuer": "MiAppApi",
    "Audience": "MiAppClient",
    "ExpirationMinutes": 480
  }
}
```

### Migraciones
```powershell
# Crear migración
dotnet ef migrations add NombreMigracion --project MiApp.Infrastructure

# Aplicar migraciones
dotnet ef database update --project MiApp.Infrastructure

# Ver migraciones
dotnet ef migrations list --project MiApp.Infrastructure
```

## 🚀 Ejecución

### Requisitos
- .NET 10 SDK
- SQLite
- VS Code con extensiones: C#, REST Client

### Pasos

1. **Clonar/abrir el proyecto**
```powershell
cd MiApp.API
```

2. **Restaurar dependencias**
```powershell
dotnet restore
```

3. **Aplicar migraciones**
```powershell
dotnet ef database update --project ../MiApp.Infrastructure
```

4. **Ejecutar la API**
```powershell
dotnet run
```

La API estará disponible en: `https://localhost:7046`

## 🧪 Testing de Endpoints

### Con REST Client (VS Code)
1. Instalar extensión "REST Client"
2. Abrir `MiApp.API/endpoints.http`
3. Hacer click en "Send Request"

### Con PowerShell
```powershell
$headers = @{
    "Authorization" = "Bearer YOUR_TOKEN"
    "Content-Type" = "application/json"
}

$body = @{
    email = "admin@ejemplo.com"
    password = "Admin123"
} | ConvertTo-Json

Invoke-WebRequest -Uri "https://localhost:7046/api/auth/login" `
    -Method POST `
    -Headers $headers `
    -Body $body `
    -SkipCertificateCheck
```

## ✅ Validaciones Implementadas

- **Eventos**: Nombre (max 256), descripción (max 1000), fecha futura
- **Zonas**: Precio > 0, capacidad > 0, nombre (max 100)
- **Compras**: Cantidad 1-100, validación de disponibilidad de tickets
- **Usuarios**: Email válido, contraseña mínimo 6 caracteres

## 📊 Features Implementados

- ✅ Clean Architecture (4 capas)
- ✅ CQRS + MediatR (Commands & Queries)
- ✅ JWT Authentication
- ✅ Roles basados en autorización (Admin, Reader)
- ✅ Entity Framework Core + SQLite
- ✅ FluentValidation
- ✅ Búsqueda y filtros avanzados
- ✅ Dashboard de ventas
- ✅ Gestión completa de eventos
- ✅ Sistema de compra de tickets
- ✅ HttpClient service para APIs externas

## 🔄 Próximas Mejoras

- [ ] Paginación mejorada
- [ ] Cacheo de datos
- [ ] Logging centralizado
- [ ] Documentación Swagger
- [ ] Rate limiting
- [ ] Tests unitarios
- [ ] Frontend React/Angular/Vue
- [ ] Notificaciones por email
- [ ] Reportes avanzados

## 📝 Convenciones de Código

### Commands (Cambios)
```csharp
public class CreateEventCommand : IRequest<EventDto>
{
    // Propiedades del comando
}
```

### Queries (Lecturas)
```csharp
public class GetAllEventsQuery : IRequest<IEnumerable<EventDto>>
{
    // Parámetros de la query
}
```

### DTOs (Transfer Objects)
```csharp
public class EventDto
{
    public int Id { get; set; }
    // Propiedades para transferencia
}
```

## 📞 Soporte

Para dudas sobre la implementación, revisar:
1. Validadores en `Application/Features/*/Commands` o `Queries`
2. Handlers en `Application/Features/*/Commands` o `Queries`
3. Repositorios en `Infrastructure/Persistence/Repositories`
4. Controllers en `API/Controllers`

---

**Desarrollado con Clean Architecture y Best Practices .NET** 🚀

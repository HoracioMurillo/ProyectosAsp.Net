# Sistema de Gestión de Inventario y Órdenes

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?logo=microsoftsqlserver)](https://www.microsoft.com/sql-server)
[![Entity Framework](https://img.shields.io/badge/EF%20Core-8.0-purple)](https://docs.microsoft.com/ef/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

API RESTful para gestión de productos y órdenes de compra, construida con **Clean Architecture**, **CQRS** y **Domain-Driven Design**. Incluye manejo de inventario, procesamiento de órdenes con validación de stock y arquitectura desacoplada preparada para escalar.

---

## 🎯 Propósito del Proyecto

Este proyecto demuestra la implementación de patrones arquitectónicos enterprise en .NET, aplicando principios SOLID y separación de responsabilidades. Diseñado como referencia técnica para posiciones de desarrollador .NET mid-senior.

**Casos de uso implementados:**
- Catálogo de productos con gestión de inventario
- Procesamiento de órdenes con validación de stock en tiempo real
- Control de concurrencia en operaciones de venta
- Auditoría de cambios en entidades

---

## 🏗️ Arquitectura
┌─────────────────────────────────────────────────────────────┐
│                         API Layer                           │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────────────┐ │
│  │ Controllers │  │ Middleware  │  │ Exception Handling  │ │
│  └──────┬──────┘  └─────────────┘  └─────────────────────┘ │
└─────────┼───────────────────────────────────────────────────┘
│
┌─────────▼───────────────────────────────────────────────────┐
│                     Application Layer                       │
│  ┌─────────────────┐  ┌─────────────────────────────────┐  │
│  │    Commands     │  │            Queries              │  │
│  │  (Write Model)  │  │          (Read Model)           │  │
│  │                 │  │                                 │  │
│  │ CreateProduct   │  │  GetAllProductsQuery            │  │
│  │ UpdateProduct   │  │  GetProductByIdQuery            │  │
│  │ CreateOrder     │  │                                 │  │
│  └─────────────────┘  └─────────────────────────────────┘  │
│                      MediatR Pipeline                       │
└─────────┬───────────────────────────────────────────────────┘
│
┌─────────▼───────────────────────────────────────────────────┐
│                    Domain Layer (Core)                      │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────────────┐ │
│  │  Entities   │  │  Interfaces │  │     Exceptions      │ │
│  │             │  │             │  │                     │ │
│  │   Product   │  │ IRepository │  │  NotFoundException  │ │
│  │    Order    │  │  IUnitOfWork│  │ DomainException     │ │
│  │  OrderItem  │  │             │  │                     │ │
│  └─────────────┘  └─────────────┘  └─────────────────────┘ │
│              Zero dependencies on external frameworks       │
└─────────┬───────────────────────────────────────────────────┘
│
┌─────────▼───────────────────────────────────────────────────┐
│                   Infrastructure Layer                      │
│  ┌─────────────────┐  ┌─────────────────────────────────┐  │
│  │   EF Core       │  │      Repository Implementations │  │
│  │  DbContext      │  │                                 │  │
│  │  Configurations │  │   ProductRepository             │  │
│  │  Migrations     │  │   OrderRepository               │  │
│  └─────────────────┘  │   UnitOfWork                    │  │
│                       └─────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────┘
plain
Copy

### Principios Aplicados

| Principio | Implementación | Resultado |
|-----------|---------------|-----------|
| **Single Responsibility** | Cada clase tiene un propósito único | Código mantenible y testeable |
| **Open/Closed** | Extensión mediante nuevos handlers | Sin modificar código existente |
| **Liskov Substitution** | Interfaces de repositorio | Cambiar EF por Dapper sin afectar lógica |
| **Interface Segregation** | IProductRepository, IOrderRepository separadas | Clientes no dependen de métodos que no usan |
| **Dependency Inversion** | Domain define interfaces, Infrastructure implementa | Domain independiente de tecnología |

---

## 🛠️ Stack Tecnológico

| Componente | Tecnología | Propósito |
|------------|-----------|-----------|
| Framework | .NET 8 | Runtime y base del API |
| ORM | Entity Framework Core 8 | Acceso a datos con migrations |
| Base de datos | SQL Server 2022 | Persistencia relacional |
| Patrón CQRS | MediatR 12 | Separación comandos/consultas |
| Logging | Serilog | Logs estructurados a consola y archivo |
| Documentación | Swagger/OpenAPI | Exploración interactiva de endpoints |
| Testing | xUnit | Pruebas unitarias de dominio |

---

## 📁 Estructura de Carpetas
CleanArchitecture/
├── src/
│   ├── Domain/                          # Capa más interna, sin dependencias
│   │   ├── Entities/                    # Entidades de negocio ricas
│   │   │   ├── Product.cs               # Producto con lógica de stock
│   │   │   ├── Order.cs                 # Orden con cálculo de totales
│   │   │   └── OrderItem.cs             # Línea de orden
│   │   ├── Interfaces/                  # Contratos (puertos)
│   │   │   ├── IProductRepository.cs
│   │   │   ├── IOrderRepository.cs
│   │   │   └── IUnitOfWork.cs
│   │   └── Exceptions/                  # Excepciones de dominio
│   │       ├── NotFoundException.cs
│   │       └── DomainException.cs
│   │
│   ├── Application/                     # Casos de uso, orquestación
│   │   ├── Commands/                    # Operaciones de escritura
│   │   │   ├── Products/
│   │   │   │   ├── CreateProductCommand.cs      # Handler + Command
│   │   │   │   ├── UpdateProductCommand.cs
│   │   │   │   └── UpdateStockCommand.cs
│   │   │   └── Orders/
│   │   │       └── CreateOrderCommand.cs        # Transacción compleja
│   │   ├── Queries/                     # Operaciones de lectura
│   │   │   └── Products/
│   │   │       ├── GetAllProductsQuery.cs
│   │   │       └── GetProductByIdQuery.cs
│   │   └── DTOs/                        # Data Transfer Objects
│   │       ├── ProductDto.cs
│   │       ├── OrderDto.cs
│   │       └── OrderItemDto.cs
│   │
│   ├── Infrastructure/                  # Implementaciones técnicas
│   │   ├── Data/                        # EF Core y configuraciones
│   │   │   ├── ApplicationDbContext.cs
│   │   │   └── Configurations/
│   │   │       ├── ProductConfiguration.cs      # Fluent API
│   │   │       └── OrderConfiguration.cs
│   │   └── Repositories/                # Implementación de repositorios
│   │       ├── ProductRepository.cs
│   │       ├── OrderRepository.cs
│   │       └── UnitOfWork.cs            # Transacciones coordinadas
│   │
│   └── API/                             # Interfaz HTTP
│       ├── Controllers/                 # Endpoints REST
│       │   ├── ProductsController.cs
│       │   └── OrdersController.cs
│       ├── Middleware/                  # Pipeline HTTP personalizado
│       │   └── ExceptionHandlingMiddleware.cs
│       ├── appsettings.json
│       └── Program.cs                   # Configuración y DI
│
└── tests/
└── Domain.Tests/                    # Pruebas de lógica de negocio
└── ProductTests.cs
plain
Copy

---

## ⚙️ Configuración Local

### Requisitos Previos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB, Express o Developer Edition)
- Visual Studio 2022, VS Code o JetBrains Rider

### Pasos de Instalación

**1. Clonar repositorio**
```bash
git clone https://github.com/tuusuario/CleanArchitecture.git
cd CleanArchitecture
2. Configurar base de datos
Editar src/API/appsettings.Development.json:
JSON
Copy
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=InventoryDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
3. Crear base de datos
bash
Copy
# Instalar EF Core tools (si no los tienes)
dotnet tool install --global dotnet-ef

# Ejecutar migraciones
dotnet ef database update --project src/Infrastructure --startup-project src/API
O desde Visual Studio:
powershell
Copy
Update-Database -Project Infrastructure -StartupProject API
4. Ejecutar aplicación
bash
Copy
dotnet run --project src/API
Navegar a: https://localhost:7001/swagger
🔌 API Endpoints
Productos
Table
Copy
Método	Ruta	Descripción	Request Body
GET	/api/products	Listar todos los productos	-
GET	/api/products/{id}	Obtener producto específico	-
POST	/api/products	Crear nuevo producto	Ver abajo
PUT	/api/products/{id}	Actualizar producto	Ver abajo
PATCH	/api/products/{id}/stock	Ajustar stock	{"quantity": 10}
POST /api/products
JSON
Copy
{
  "name": "Monitor LG 27 UltraGear",
  "description": "Monitor gaming 27 pulgadas, 144Hz, 1ms, QHD",
  "price": 450.00,
  "stockQuantity": 15
}
PUT /api/products/{id}
JSON
Copy
{
  "name": "Monitor LG 27 UltraGear QHD",
  "description": "Monitor gaming 27 pulgadas, 144Hz, 1ms, QHD, IPS",
  "price": 475.00
}
Órdenes
Table
Copy
Método	Ruta	Descripción	Request Body
POST	/api/orders	Crear orden de compra	Ver abajo
GET	/api/orders/{id}	Consultar orden	-
POST /api/orders
JSON
Copy
{
  "customerName": "María González",
  "customerEmail": "maria.gonzalez@empresa.com",
  "items": [
    {
      "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "quantity": 2
    },
    {
      "productId": "8a9c5e3b-1234-5678-9abc-def012345678",
      "quantity": 1
    }
  ]
}
Respuesta exitosa (201 Created):
JSON
Copy
{
  "id": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "customerName": "María González",
  "customerEmail": "maria.gonzalez@empresa.com",
  "orderDate": "2024-01-15T14:30:00Z",
  "totalAmount": 1375.00,
  "status": "Pending",
  "items": [
    {
      "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "productName": "Monitor LG 27 UltraGear",
      "quantity": 2,
      "unitPrice": 450.00,
      "totalPrice": 900.00
    }
  ]
}
🧪 Testing
Ejecutar suite de pruebas:
bash
Copy
dotnet test
Cobertura actual:
✅ Creación de productos con validación de precio
✅ Actualización de stock con validación de cantidad
✅ Cálculo de totales en órdenes
✅ Manejo de stock insuficiente (excepciones de dominio)
🎯 Decisiones Técnicas Clave
¿Por qué Clean Architecture?
La lógica de negocio (Domain) no depende de frameworks externos. Podemos cambiar EF Core por NHibernate, o SQL Server por PostgreSQL, sin tocar una línea de código de negocio.
¿Por qué CQRS con MediatR?
Separamos operaciones de lectura y escritura. En el futuro, podemos escalar independientemente: replicar lecturas en read replicas, o agregar caché en queries sin afectar comandos.
¿Por qué Repository + Unit of Work?
La creación de una orden requiere:
Validar stock de cada producto
Descontar stock
Crear la orden
Crear los items
Todo en una transacción atómica. UnitOfWork coordina esto sin exponer DbContext a Application.
Entidades Ricas vs Anémicas
csharp
Copy
// ❌ Entidad Anémica (solo datos)
public class Product {
    public Guid Id { get; set; }
    public string Name { get; set; }
    public int Stock { get; set; }
}

// ✅ Entidad Rica (datos + comportamiento)
public class Product {
    public void UpdateStock(int quantity) {
        if (Stock + quantity < 0)
            throw new InvalidOperationException("Stock insuficiente");
        Stock += quantity;
        UpdatedAt = DateTime.UtcNow;
    }
}
🚀 Roadmap
[ ] Autenticación JWT: Integrar ASP.NET Core Identity
[ ] Eventos de Dominio: Publicar eventos cuando se crea una orden
[ ] Soft Delete: Implementar eliminación lógica con Global Query Filters
[ ] Paginación: Agregar paginación en listados con Specification Pattern
[ ] Caché: Redis para queries frecuentes
[ ] Validación: FluentValidation en pipeline de MediatR
[ ] Observabilidad: OpenTelemetry y métricas
[ ] Tests de Integración: TestContainers con SQL Server en Docker
📄 Licencia
MIT License - ver LICENSE para detalles.
👤 Autor
Horacio Murillo Guadamuz - Desarrollador .NET
LinkedIn | https://github.com/HoracioMurillo | Email: horacio89@hotmail.es

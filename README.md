# API de Facturación e Inventario

API REST completa para gestión de facturación e inventario, construida con **ASP.NET Core (.NET 10)**, **Entity Framework Core** y **SQL Server**.

## Características

- **Autenticación JWT** con roles (Admin, Supervisor, Vendedor)
- **Gestión de Productos** con control de stock (entradas/salidas)
- **Facturación completa** con cálculo automático de IVA (13%)
- **Gestión de Categorías**
- **Alertas de stock bajo**
- **Swagger UI** documentado
- **Arquitectura en capas**: Entities → Data → Services → Controllers

## Requisitos

- .NET 10 SDK
- SQL Server 2019+
- Visual Studio 2022+ o VS Code

## Inicio Rápido

### 1. Clonar y configurar

```bash
git clone <repo-url>
cd FacturacionInventario
```

### 2. Configurar conexión a BD

Editar `FacturacionInventario.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=FacturacionInventarioDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "SecretKey": "TU_CLAVE_SECRETA_MINIMO_32_CARACTERES_AQUI"
  }
}
```

### 3. Aplicar migraciones

```bash
cd FacturacionInventario.API
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Ejecutar

```bash
dotnet run
```

Swagger disponible en: `https://localhost:5001/swagger`

## Endpoints

### Auth
| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/auth/register` | Registrar usuario |
| POST | `/api/auth/login` | Iniciar sesión → JWT |

### Productos
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/productos` | Listar (filtros: activo, categoriaId, busqueda) |
| GET | `/api/productos/{id}` | Obtener por ID |
| GET | `/api/productos/stock-bajo` | Productos con stock bajo |
| POST | `/api/productos` | Crear (Admin/Supervisor) |
| PUT | `/api/productos/{id}` | Actualizar (Admin/Supervisor) |
| DELETE | `/api/productos/{id}` | Eliminar (Admin) |
| PATCH | `/api/productos/{id}/stock` | Ajustar stock (entrada/salida) |

### Facturas
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/facturas` | Listar (filtros: desde, hasta, estado) |
| GET | `/api/facturas/{id}` | Obtener por ID |
| GET | `/api/facturas/resumen` | Estadísticas |
| POST | `/api/facturas` | Crear factura |
| PATCH | `/api/facturas/{id}/estado` | Cambiar estado |

### Categorías
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET | `/api/categorias` | Listar |
| POST | `/api/categorias` | Crear |
| PUT | `/api/categorias/{id}` | Actualizar |
| DELETE | `/api/categorias/{id}` | Eliminar |

## Roles

| Rol | Permisos |
|-----|----------|
| Admin | CRUD completo |
| Supervisor | Crear/Editar productos y categorías |
| Vendedor | Crear facturas, ver todo |

## Arquitectura

```
FacturacionInventario.API/
├── Controllers/     # Endpoints REST
├── Services/        # Lógica de negocio (interfaces + implementaciones)
├── Entities/        # Modelos de dominio
├── DTOs/            # Objetos de transferencia de datos
├── Data/            # AppDbContext (EF Core)
└── Program.cs       # Configuración y DI
```

## Tecnologías

- ASP.NET Core 10
- Entity Framework Core 9 + SQL Server
- JWT Bearer Authentication
- Swagger / OpenAPI
- BCrypt.Net (hash de contraseñas)

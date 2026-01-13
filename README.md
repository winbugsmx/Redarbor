# Inventory Management System API

Sistema de gestión de inventario de productos desarrollado como API RESTful, implementando buenas prácticas de programación, patrones de diseño y principios SOLID.

## 📋 Tabla de Contenidos

- [Descripción](#descripción)
- [Arquitectura y Tecnologías](#arquitectura-y-tecnologías)
- [Estructura del Proyecto](#estructura-del-proyecto)
- [Requisitos Previos](#requisitos-previos)
- [Configuración](#configuración)
- [Ejecución](#ejecución)
- [Documentación de la API](#documentación-de-la-api)
- [Endpoints](#endpoints)
- [Autenticación](#autenticación)
- [Pruebas Unitarias](#pruebas-unitarias)
- [Docker](#docker)

## 📝 Descripción

API RESTful para la gestión de un sistema de inventario que permite:

- **Gestión de Categorías**: CRUD completo para categorías de productos
- **Gestión de Productos**: CRUD completo para productos con SKU único
- **Movimientos de Inventario**: Registro de entradas y salidas de productos con actualización automática de stock
- **Autenticación**: Sistema de autenticación mediante JWT (oAuth2)

## 🏗️ Arquitectura y Tecnologías

### Arquitectura

La solución implementa una **arquitectura en capas** con separación de responsabilidades:

- **Domain Layer**: Entidades de dominio puras, sin dependencias externas
- **Application Layer**: Casos de uso, comandos y queries (CQRS)
- **Infrastructure Layer**: Implementaciones de persistencia (EF Core + Dapper)
- **WebAPI Layer**: Controladores, DTOs, validaciones y configuración

### Patrones de Diseño

- **CQRS (Command Query Responsibility Segregation)**: Separación de operaciones de lectura y escritura
- **Repository Pattern**: Abstracción de acceso a datos
- **Dependency Injection**: Inversión de control para desacoplamiento

### Stack Tecnológico

- **.NET 8.0**: Framework principal
- **Entity Framework Core 8.0.22**: Para operaciones de **lectura** (ORM)
- **Dapper 2.1.66**: Para operaciones de **escritura** (Micro-ORM)
- **SQL Server 2022**: Base de datos relacional
- **JWT Bearer**: Autenticación oAuth2
- **FluentValidation**: Validación de requests
- **Swagger/OpenAPI**: Documentación interactiva de la API
- **xUnit + Moq**: Framework de pruebas unitarias
- **Docker & Docker Compose**: Containerización

## 📁 Estructura del Proyecto

```
Inventory/
├── Inventory.Domain/              # Capa de dominio
│   ├── Categories/
│   ├── Products/
│   ├── Inventory/
│   └── Stocks/
│
├── Inventory.Application/         # Capa de aplicación (CQRS)
│   ├── Categories/
│   │   ├── Commands/              # Create, Update, Delete
│   │   └── Queries/               # GetById, GetAll
│   ├── Products/
│   │   ├── Commands/
│   │   └── Queries/
│   ├── InventoryMovements/
│   │   ├── Commands/
│   │   └── Queries/
│   └── Common/
│       ├── Abstractions/          # Interfaces CQRS
│       └── Services/              # Executors, DateTimeProvider
│
├── Inventory.Infrastructure/      # Capa de infraestructura
│   ├── Persistence/
│   │   ├── InventoryDbContext.cs  # EF Core DbContext
│   │   ├── Configurations/        # Fluent API configurations
│   │   └── Migrations/            # EF Core migrations
│   ├── Repositories/
│   │   ├── Read/                  # Repositorios con EF Core
│   │   └── Write/                 # Repositorios con Dapper
│   └── Services/
│
├── Inventory.WebAPI/              # Capa de presentación
│   ├── Controllers/               # API Controllers
│   ├── Dtos/                      # Data Transfer Objects
│   ├── Validators/                # FluentValidation validators
│   └── Auth/                      # JWT Service
│
├── Inventory.UnitTesting/         # Pruebas unitarias
│   ├── Handlers/
│   └── Repositories/
│
├── docker-compose.yml             # Orquestación de contenedores
├── setup-database.ps1            # Script de configuración (PowerShell)
└── README.md                      # Este archivo
```

## 🔧 Requisitos Previos

### Software Necesario

- **.NET 8.0 SDK** o superior
- **Docker Desktop** (para ejecutar con contenedores)
- **SQL Server** (opcional, si no se usa Docker)
- **Git** (para clonar el repositorio)
- **Visual Studio 2022** o **Visual Studio Code** (recomendado)

### Herramientas Opcionales

- **Postman** o **Insomnia** (para probar la API)
- **SQL Server Management Studio (SSMS)** (para gestionar la BD)

## ⚙️ Configuración

### 1. Clonar el Repositorio

```bash
git clone <url-del-repositorio>
cd Redarbor
```

### 2. Configurar Variables de Entorno

La aplicación utiliza exclusivamente variables de entorno para la configuración (regla 5 de Clean Code). Las siguientes variables son requeridas:

#### Variables Requeridas

- `ConnectionStrings__DefaultConnection`: Cadena de conexión a SQL Server
- `JWT__SECRET_KEY`: Clave secreta para firmar tokens JWT (mínimo 32 caracteres)
- `JWT__ISSUER`: Emisor del token JWT
- `JWT__AUDIENCE`: Audiencia del token JWT
- `JWT__EXPIRATION_MINUTES`: Tiempo de expiración del token en minutos

#### Configuración para Docker (Recomendado)

Las variables de entorno están configuradas en `docker-compose.yml`. Puedes modificarlas directamente en el archivo:

```yaml
environment:
  - ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=InventoryDB;User Id=sa;Password=TuPassword;TrustServerCertificate=True;MultipleActiveResultSets=true
  - JWT__SECRET_KEY=TuClaveSecretaDeAlMenos32CaracteresParaJWT
  - JWT__ISSUER=InventoryAPI
  - JWT__AUDIENCE=InventoryAPI
  - JWT__EXPIRATION_MINUTES=60
```

#### Configuración para Ejecución Local

En Windows (PowerShell):
```powershell
$env:ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=InventoryDB;User Id=sa;Password=TuPassword;TrustServerCertificate=True;MultipleActiveResultSets=true"
$env:JWT__SECRET_KEY="TuClaveSecretaDeAlMenos32CaracteresParaJWT"
$env:JWT__ISSUER="InventoryAPI"
$env:JWT__AUDIENCE="InventoryAPI"
$env:JWT__EXPIRATION_MINUTES="60"
```

En Linux/Mac (Bash):
```bash
export ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=InventoryDB;User Id=sa;Password=TuPassword;TrustServerCertificate=True;MultipleActiveResultSets=true"
export JWT__SECRET_KEY="TuClaveSecretaDeAlMenos32CaracteresParaJWT"
export JWT__ISSUER="InventoryAPI"
export JWT__AUDIENCE="InventoryAPI"
export JWT__EXPIRATION_MINUTES="60"
```

**Nota:** El archivo `appsettings.json` ya no se utiliza para configuración crítica. La aplicación lanzará una excepción si las variables de entorno requeridas no están definidas.

## 🚀 Ejecución

### Opción 1: Ejecución con Docker (Recomendado)

Esta es la forma más sencilla de ejecutar la aplicación completa:

#### Paso 1: Levantar los servicios

```bash
docker-compose up -d
```

Este comando:
- Descarga e inicia SQL Server en un contenedor
- Construye e inicia la API en un contenedor
- Aplica automáticamente las migraciones de base de datos
- Configura la red entre contenedores

#### Paso 2: Verificar que los servicios estén corriendo

```bash
docker-compose ps
```

Deberías ver ambos contenedores (`inventory-sqlserver` e `inventory-api`) en estado `Up`.

#### Paso 3: Verificar logs (opcional)

```bash
# Logs de la API
docker-compose logs -f api

# Logs de SQL Server
docker-compose logs -f sqlserver
```

#### Paso 4: Acceder a la API

- **API Base URL**: `http://localhost:8080`
- **Swagger UI**: `http://localhost:8080/swagger`
- **Health Check**: `http://localhost:8080/health`

#### Detener los servicios

```bash
docker-compose down
```

Para eliminar también los volúmenes (incluyendo la base de datos):

```bash
docker-compose down -v
```

### Opción 2: Ejecución Local (Sin Docker)

#### Paso 1: Configurar Base de Datos

Asegúrate de tener SQL Server corriendo localmente o en un contenedor:

```bash
# Si usas Docker solo para SQL Server
docker-compose up -d sqlserver
```

#### Paso 2: Aplicar Migraciones

```bash
cd Inventory.WebAPI
dotnet ef database update --project ..\Inventory.Infrastructure --startup-project .
```

#### Paso 3: Ejecutar la API

```bash
cd Inventory.WebAPI
dotnet run
```

La API estará disponible en:
- **HTTP**: `http://localhost:5000`
- **HTTPS**: `https://localhost:5001`
- **Swagger**: `https://localhost:5001/swagger`

### Opción 3: Usar Script de Configuración (Windows PowerShell)

Ejecuta el script proporcionado:

```powershell
.\setup-database.ps1
```

Este script:
- Limpia contenedores anteriores
- Levanta todos los servicios con Docker Compose
- Espera a que la API esté lista
- Muestra información de conexión

## 📚 Documentación de la API

### Swagger UI

Una vez que la API esté corriendo, accede a la documentación interactiva:

**Con Docker:**
```
http://localhost:8080/swagger
```

**Ejecución local:**
```
https://localhost:5001/swagger
```

Swagger proporciona:
- Documentación completa de todos los endpoints
- Esquemas de request/response
- Capacidad de probar endpoints directamente desde el navegador
- Configuración de autenticación JWT

## 🔌 Endpoints

### Autenticación

#### `POST /api/auth/login`
Obtiene un token JWT para autenticación.

**Request:**
```json
{
  "username": "usuario",
  "password": "contraseña"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresAt": "2024-01-01T12:00:00Z"
}
```

### Categorías

Todos los endpoints de categorías requieren autenticación JWT.

- `GET /api/categories` - Obtener todas las categorías
- `GET /api/categories/{id}` - Obtener categoría por ID
- `POST /api/categories` - Crear nueva categoría
- `PUT /api/categories/{id}` - Actualizar categoría
- `DELETE /api/categories/{id}` - Eliminar categoría

### Productos

Todos los endpoints de productos requieren autenticación JWT.

- `GET /api/products` - Obtener todos los productos
- `GET /api/products/{id}` - Obtener producto por ID
- `POST /api/products` - Crear nuevo producto
- `PUT /api/products/{id}` - Actualizar producto
- `DELETE /api/products/{id}` - Eliminar producto

### Movimientos de Inventario

Todos los endpoints de movimientos requieren autenticación JWT.

- `POST /api/inventorymovements` - Registrar movimiento de inventario
- `GET /api/inventorymovements/product/{productId}` - Obtener movimientos por producto

### Health Check

- `GET /health` - Verificar estado de la API

## 🔐 Autenticación

La API utiliza **JWT (JSON Web Tokens)** para autenticación oAuth2.

### Cómo Autenticarse

1. **Obtener Token:**
   ```bash
   POST /api/auth/login
   Content-Type: application/json
   
   {
     "username": "usuario",
     "password": "contraseña"
   }
   ```

2. **Usar el Token:**
   Incluye el token en el header `Authorization` de todas las peticiones:
   ```
   Authorization: Bearer <tu-token-jwt>
   ```

### En Swagger

1. Ejecuta el endpoint `/api/auth/login` desde Swagger
2. Copia el `token` de la respuesta
3. Haz clic en el botón **"Authorize"** (🔒) en la parte superior de Swagger
4. Ingresa: `Bearer <tu-token>`
5. Haz clic en **"Authorize"** y luego **"Close"**
6. Ahora todos los endpoints protegidos estarán disponibles

## 🧪 Pruebas Unitarias

### Ejecutar Pruebas

```bash
# Desde la raíz del proyecto
dotnet test

# Ejecutar pruebas de un proyecto específico
dotnet test Inventory.UnitTesting/Inventory.UnitTesting.csproj

# Con cobertura de código
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

### Estructura de Pruebas

Las pruebas unitarias están organizadas en:

- **Handlers/**: Pruebas de command/query handlers
- **Repositories/**: Pruebas de repositorios

### Tecnologías de Pruebas

- **xUnit**: Framework de pruebas
- **Moq**: Framework de mocking
- **Coverlet**: Análisis de cobertura de código

## 🐳 Docker

### Estructura de Contenedores

El `docker-compose.yml` define dos servicios:

1. **sqlserver**: Contenedor de SQL Server 2022
   - Puerto: `1433`
   - Usuario: `sa`
   - Password: Configurado en `docker-compose.yml`

2. **api**: Contenedor de la API .NET
   - Puerto HTTP: `8080`
   - Puerto HTTPS: `8081`

### Comandos Docker Útiles

```bash
# Ver logs en tiempo real
docker-compose logs -f api

# Reiniciar un servicio específico
docker-compose restart api

# Reconstruir la imagen de la API
docker-compose build api

# Ver estado de los contenedores
docker-compose ps

# Ejecutar comandos dentro del contenedor
docker exec -it inventory-api bash
```

### Volúmenes

- `sqlserver_data`: Persiste los datos de SQL Server
- Archivos de configuración montados como volúmenes de solo lectura

## 📊 Base de Datos

### Esquema de Base de Datos

La base de datos `InventoryDB` contiene las siguientes tablas:

- **Categories**: Categorías de productos
- **Products**: Productos del inventario
- **InventoryMovements**: Movimientos de entrada/salida
- **ProductStocks**: Stock actual por producto (read model)

### Migraciones

Las migraciones de Entity Framework Core se aplican automáticamente al iniciar la API.

Para crear una nueva migración manualmente:

```bash
cd Inventory.WebAPI
dotnet ef migrations add NombreMigracion --project ..\Inventory.Infrastructure --startup-project .
```

Para aplicar migraciones manualmente:

```bash
cd Inventory.WebAPI
dotnet ef database update --project ..\Inventory.Infrastructure --startup-project .
```

## 🔍 Depuración

### Depurar en Visual Studio

1. Abre la solución `Inventory.sln`
2. Establece `Inventory.WebAPI` como proyecto de inicio
3. Asegúrate de que SQL Server esté corriendo (local o Docker)
4. Presiona `F5` para iniciar con depuración

### Depurar con Docker

1. Ejecuta `docker-compose up -d sqlserver` para tener solo la BD
2. Configura la cadena de conexión en `appsettings.json` para apuntar a `localhost,1433`
3. Ejecuta la API localmente desde Visual Studio
4. Los breakpoints funcionarán normalmente

## 📝 Notas Importantes

### Separación de Lectura/Escritura

- **Entity Framework Core**: Se usa exclusivamente para operaciones de **lectura**
- **Dapper**: Se usa exclusivamente para operaciones de **escritura**

Esta separación permite optimizar el rendimiento según el tipo de operación.

### Sin Foreign Keys Físicas

Como se especifica en los requisitos, las relaciones entre tablas son **lógicas** (no hay FOREIGN KEY constraints físicas en la base de datos). Las validaciones de integridad se realizan a nivel de aplicación.

### Clean Code

El código sigue las 8 reglas de Clean Code:
- Código 100% en inglés
- Sin espacios en blanco innecesarios
- Métodos autodescriptivos
- Funciones con única responsabilidad
- Variables de configuración desde variables de entorno (implementado)
- Un archivo por clase
- Sin código comentado
- Pasar objetos como parámetros

## 🐛 Solución de Problemas

### Error: No se puede conectar a SQL Server

1. Verifica que el contenedor de SQL Server esté corriendo:
   ```bash
   docker ps | grep sqlserver
   ```

2. Verifica la variable de entorno `ConnectionStrings__DefaultConnection`:
   ```bash
   # En Docker
   docker-compose config | grep ConnectionStrings
   
   # Localmente
   echo $ConnectionStrings__DefaultConnection
   ```

3. Verifica los logs de SQL Server:
   ```bash
   docker-compose logs sqlserver
   ```

### Error: Las migraciones no se aplican

1. Verifica que la base de datos `InventoryDB` exista
2. Verifica los permisos del usuario `sa`
3. Revisa los logs de la API para ver errores específicos

### Error: Puerto ya en uso

Si los puertos 8080, 8081 o 1433 están ocupados:

1. Modifica los puertos en `docker-compose.yml`
2. O detén el servicio que está usando el puerto

## 📞 Soporte

Para problemas o preguntas sobre el proyecto, consulta:
- La documentación de Swagger en `/swagger`
- Los logs de la aplicación
- El código fuente y comentarios

## 📄 Licencia

Este proyecto fue desarrollado como prueba técnica.

---

**Desarrollado con ❤️ siguiendo principios SOLID y Clean Code**

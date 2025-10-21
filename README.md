# MIMETA Web API

## 📋 Descripción del Proyecto

**MIMETA Web API** es una API REST desarrollada en .NET 8 que implementa una arquitectura hexagonal (Clean Architecture) para la gestión de inversiones crediticias. El sistema proporciona funcionalidades completas para la administración de usuarios, productos financieros, clientes y catálogos del negocio.

## 🏗️ Arquitectura

El proyecto sigue los principios de **Clean Architecture** con una separación clara de responsabilidades:

```
MIMETAWebAPI/
├── MIMETAWebAPI/                    # Capa de Presentación (API Controllers)
├── MIMETAWebAPI.Application/        # Capa de Aplicación (Services, DTOs, Interfaces)
├── MIMETAWebAPI.Domain/             # Capa de Dominio (Entities, Repositories, Enums)
└── MIMETAWebAPI.Infraestructure/    # Capa de Infraestructura (Data Access, External Services)
```

### 🎯 Principios Arquitectónicos

- **Separación de Responsabilidades**: Cada capa tiene una responsabilidad específica
- **Inversión de Dependencias**: Las capas internas no dependen de las externas
- **Testabilidad**: Fácil testing unitario e integración
- **Mantenibilidad**: Código limpio y bien estructurado
- **Escalabilidad**: Fácil adición de nuevas funcionalidades

## 🚀 Tecnologías Utilizadas

### Backend
- **.NET 8** - Framework principal
- **ASP.NET Core Web API** - Para la creación de la API REST
- **Entity Framework Core** - ORM para acceso a datos
- **MySQL** - Base de datos principal
- **JWT Authentication** - Autenticación basada en tokens
- **BCrypt** - Hashing de contraseñas
- **Swagger/OpenAPI** - Documentación de la API

### Patrones de Diseño
- **Repository Pattern** - Abstracción del acceso a datos
- **Service Layer Pattern** - Lógica de negocio
- **DTO Pattern** - Transferencia de datos
- **Dependency Injection** - Inyección de dependencias
- **CQRS** - Separación de comandos y consultas

## 📁 Estructura del Proyecto

### 🎮 Capa de Presentación (`MIMETAWebAPI/`)
- **Controllers**: Controladores REST API
  - `Catalogs/` - Gestión de catálogos (Bancos, Empresas, Agencias, etc.)
  - `CreditInversion/` - Gestión de inversiones crediticias
  - `Navigation/` - Control de acceso y navegación

### 🔧 Capa de Aplicación (`MIMETAWebAPI.Application/`)
- **Services**: Lógica de negocio
- **DTOs**: Objetos de transferencia de datos
- **Interfaces**: Contratos de servicios
- **Enums**: Enumeraciones del negocio

### 🏛️ Capa de Dominio (`MIMETAWebAPI.Domain/`)
- **Entities**: Entidades del dominio
- **Repositories**: Interfaces de repositorios
- **Enums**: Enumeraciones del dominio
- **Utils**: Utilidades del dominio

### 🗄️ Capa de Infraestructura (`MIMETAWebAPI.Infraestructure/`)
- **Persistence**: Configuración de Entity Framework
- **Repositories**: Implementaciones de repositorios
- **Services**: Servicios externos (Email, QR Codes, etc.)

## 🗃️ Modelo de Datos

### Entidades Principales

#### 👥 Usuarios y Autenticación
- **User**: Gestión de usuarios del sistema
- **Role**: Roles y permisos
- **UserSession**: Sesiones de usuario
- **AuditLogin**: Auditoría de logins

#### 🏢 Catálogos
- **Company**: Empresas
- **Agency**: Agencias
- **Bank**: Bancos
- **InstitutionDocument**: Documentos de identificación

#### 💰 Inversiones Crediticias
- **Customer**: Clientes
- **Product**: Productos financieros
- **CustomerIdentification**: Identificación de clientes
- **CustomerResidence**: Residencia de clientes

## 🔐 Seguridad

### Autenticación
- **JWT Tokens**: Autenticación basada en tokens
- **Claims**: Información del usuario en el token
- **Session Management**: Control de sesiones activas

### Autorización
- **Role-based Access**: Control de acceso basado en roles
- **Menu Permissions**: Permisos granulares por menú
- **Middleware**: Validación de sesiones

### Protección de Datos
- **Password Hashing**: BCrypt para contraseñas
- **CORS**: Configuración de políticas CORS
- **HTTPS**: Forzado en producción

## 📊 Funcionalidades Principales

### 🏦 Gestión de Catálogos
- ✅ CRUD completo para Bancos, Empresas, Agencias
- ✅ Gestión de roles y permisos
- ✅ Administración de usuarios
- ✅ Documentos de identificación

### 👤 Gestión de Clientes
- ✅ Registro de clientes individuales y jurídicos
- ✅ Validación de documentos de identidad
- ✅ Gestión de direcciones y residencias
- ✅ Códigos únicos de cliente

### 💳 Gestión de Productos
- ✅ CRUD de productos financieros
- ✅ Configuración de condiciones financieras
- ✅ Gestión de contratos
- ✅ Auditoría de cambios

### 🔍 Navegación y Acceso
- ✅ Sistema de menús dinámicos
- ✅ Control de permisos por rol
- ✅ Auditoría de accesos

## 🛠️ Configuración y Instalación

### Prerrequisitos
- .NET 8 SDK
- MySQL Server 8.0+
- Visual Studio 2022 o VS Code

### Instalación

1. **Clonar el repositorio**
```bash
git clone <repository-url>
cd MIMETAWebAPI
```

2. **Restaurar dependencias**
```bash
dotnet restore
```

3. **Configurar la base de datos**
```bash
# Actualizar connection string en appsettings.json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=MIMETA;User=root;Password=yourpassword;"
}
```

4. **Ejecutar migraciones**
```bash
dotnet ef database update
```

5. **Ejecutar la aplicación**
```bash
dotnet run --project MIMETAWebAPI
```

### Variables de Entorno

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MIMETA;User=root;Password=password;"
  },
  "JWT": {
    "Key": "SecretMIMETAWebAPI_2024_SeguraClaveLarga!",
    "Issuer": "MIMETA",
    "Audience": "MIMETA-Users"
  }
}
```

## 📚 Documentación de la API

### Swagger UI
Una vez ejecutada la aplicación, la documentación interactiva estará disponible en:
```
https://localhost:7000/swagger
```

### Endpoints Principales

#### 🔐 Autenticación
- `POST /api/access/login` - Iniciar sesión
- `POST /api/access/logout` - Cerrar sesión

#### 👥 Usuarios
- `GET /api/user` - Listar usuarios
- `POST /api/user` - Crear usuario
- `PUT /api/user/{id}` - Actualizar usuario
- `DELETE /api/user` - Eliminar usuarios

#### 🏦 Bancos
- `GET /api/bank` - Listar bancos
- `POST /api/bank` - Crear banco
- `PUT /api/bank/{id}` - Actualizar banco
- `DELETE /api/bank` - Eliminar bancos

#### 💳 Productos
- `GET /api/product` - Listar productos
- `POST /api/product` - Crear producto
- `PUT /api/product/{id}` - Actualizar producto
- `DELETE /api/product/{id}` - Eliminar producto

#### 👤 Clientes
- `GET /api/customer` - Listar clientes
- `GET /api/customer/{id}` - Obtener cliente
- `PATCH /api/customer/save-changes` - Guardar cambios
- `DELETE /api/customer/{id}` - Eliminar cliente

## 🧪 Testing

### Ejecutar Tests
```bash
dotnet test
```

### Cobertura de Código
```bash
dotnet test --collect:"XPlat Code Coverage"
```

## 🚀 Despliegue

### Docker
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["MIMETAWebAPI/MIMETAWebAPI.csproj", "MIMETAWebAPI/"]
RUN dotnet restore "MIMETAWebAPI/MIMETAWebAPI.csproj"
COPY . .
WORKDIR "/src/MIMETAWebAPI"
RUN dotnet build "MIMETAWebAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MIMETAWebAPI.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MIMETAWebAPI.dll"]
```

### Azure App Service
1. Configurar variables de entorno
2. Configurar connection string
3. Desplegar desde Azure DevOps o GitHub Actions

## 📈 Monitoreo y Logging

### Logging
- **Serilog**: Logging estructurado
- **NLog**: Alternativa de logging
- **Application Insights**: Monitoreo en Azure

### Métricas
- Performance counters
- Request/Response times
- Error rates
- Database query performance

## 🔧 Configuración de Desarrollo

### Visual Studio Code
```json
{
  "dotnet.defaultSolution": "MIMETAWebAPI.sln",
  "files.exclude": {
    "**/bin": true,
    "**/obj": true
  }
}
```

### Git Hooks
```bash
# Pre-commit hook para formateo de código
dotnet format --verify-no-changes
```

## 🤝 Contribución

### Flujo de Trabajo
1. Fork del repositorio
2. Crear feature branch (`git checkout -b feature/nueva-funcionalidad`)
3. Commit de cambios (`git commit -m 'Agregar nueva funcionalidad'`)
4. Push al branch (`git push origin feature/nueva-funcionalidad`)
5. Crear Pull Request

### Estándares de Código
- **C# Coding Standards**: Seguir convenciones de Microsoft
- **Clean Code**: Código limpio y legible
- **SOLID Principles**: Aplicar principios SOLID
- **Unit Tests**: Cobertura mínima del 80%

## 📝 Changelog

### v1.0.0 (2024-01-XX)
- ✅ Implementación inicial de la API
- ✅ Sistema de autenticación JWT
- ✅ Gestión de usuarios y roles
- ✅ CRUD de catálogos
- ✅ Gestión de clientes
- ✅ Gestión de productos financieros
- ✅ Sistema de auditoría

## 📞 Soporte

Para soporte técnico o consultas:
- **Email**: soporte@mimeta.com
- **Documentación**: [Wiki del proyecto]
- **Issues**: [GitHub Issues]

## 📄 Licencia

Este proyecto está bajo la Licencia MIT. Ver el archivo `LICENSE` para más detalles.

---

**Desarrollado con ❤️ por el equipo de MIMETA**

# .NET Web API Project Structure (API + Solution Structure)

This document defines the **mandatory project structure** and **API-level standards** for all **.NET Core Web API** projects.

---

## 1. Solution Structure (3-Tier Architecture)

### 1.1. Project Naming Rules

Project names must follow this pattern: **ProjectName + Layer Suffix**. Only the following suffixes are allowed:

| Project Type | Naming Convention | Example |
|---|---|---|
| Entities / Domain Models | `ProjectName.Entities` | `MyApp.Entities` |
| Repositories / Data Access | `ProjectName.Repositories` | `MyApp.Repositories` |
| Services / Business Logic | `ProjectName.Services` | `MyApp.Services` |
| Main API / Presentation | `ProjectName` (no suffix) | `MyApp` |
| Models / DTOs | **Inside Repositories project only** | `MyApp.Repositories/Models` |
| Unit Tests | `ProjectName.Tests` | `MyApp.Tests` |

**CRITICAL:** No Models folder in the main API project. All DTOs and models MUST be in `MyApp.Repositories/Models/`

No other suffix variations are permitted (e.g., `.DataAccess`, `.Core`, `.Business` are not allowed without explicit approval).

---

### 1.2. Solution Folder Structure

```text
MySolution/
├── .gitignore                          // Git ignore file (mandatory — see Section 1.6)
├── MySolution.sln
│
├── MyApp/                              // Main API project (Presentation layer)
│   ├── Controllers/
│   ├── Middleware/
│   ├── Program.cs
│   └── MyApp.csproj
│
├── MyApp.Entities/                     // Domain models / DB entities
│   ├── Entities/                       // Scaffolded entity classes here
│   ├── MyAppDbContext.cs               // Scaffolded DbContext at root level
│   └── MyApp.Entities.csproj
│
├── MyApp.Repositories/                 // Data access layer
│   ├── Interfaces/                     // IRepository interfaces (separate folder)
│   ├── Repositories/                   // Repository implementations (separate folder)
│   ├── Models/                         // ALL DTOs and custom models HERE ONLY
│   ├── Utility/                        // For Repositories constants or utilities
│   └── MyApp.Repositories.csproj
│
├── MyApp.Services/                     // Business logic layer
│   ├── Interfaces/                     // IService interfaces (separate folder)
│   ├── Services/                       // Service implementations (separate folder)
│   ├── Utility/                        // For service constants or utilities
│   └── MyApp.Services.csproj
│
└── MyApp.Tests/                        // Test project — at solution root level (same level as other projects)
    ├── Controllers/
    │   └── UsersControllerTests.cs
    ├── Services/
    │   └── UsersServiceTests.cs
    └── MyApp.Tests.csproj
```

---

### 1.3. Interface and Implementation Separation (Mandatory)

Interfaces and their implementations must always be in separate folders within each project. This applies to both Services and Repositories:

```text
MyApp.Services/
├── Interfaces/
│   ├── IUsersService.cs
│   └── IProductsService.cs
└── Services/
    ├── UsersService.cs
    └── ProductsService.cs

MyApp.Repositories/
├── Interfaces/
│   ├── IUsersRepo.cs
│   └── IProductsRepo.cs
├── Repositories/
│   ├── UsersRepo.cs
│   └── ProductsRepo.cs
└── Models/                            // ALL DTOs HERE
    ├── CreateUserRequest.cs
    ├── UpdateUserRequest.cs
    ├── UserResponse.cs
    ├── CreateProductRequest.cs
    └── ProductResponse.cs
```

**CRITICAL:** Placing an interface and its implementation in the same folder or file is forbidden.

**CRITICAL:** DTOs and Models MUST be in `Repositories/Models` folder ONLY. No Models folder in the main API project.

---

### 1.4. Project References (Mandatory)

Project references must follow this strict dependency chain — no circular references are allowed:

| Project | Must Reference |
|---|---|
| `MyApp` (Main API) | `MyApp.Services` |
| `MyApp.Services` | `MyApp.Repositories` |
| `MyApp.Repositories` | `MyApp.Entities` |	
| `MyApp.Entities` | No internal project references |
| `MyApp.Tests` | All projects it tests (`MyApp`, `MyApp.Services`, `MyApp.Repositories`) |

Example `.csproj` snippets:

```xml
<!-- MyApp.csproj (Main API) -->
<ItemGroup>
  <ProjectReference Include="..\MyApp.Services\MyApp.Services.csproj" />
  <ProjectReference Include="..\MyApp.Repositories\MyApp.Repositories.csproj" />  <!-- For DTOs/Models only -->
</ItemGroup>

<!-- MyApp.Services.csproj -->
<ItemGroup>
  <ProjectReference Include="..\MyApp.Repositories\MyApp.Repositories.csproj" />
</ItemGroup>

<!-- MyApp.Repositories.csproj -->
<ItemGroup>
  <ProjectReference Include="..\MyApp.Entities\MyApp.Entities.csproj" />
</ItemGroup>

<!-- MyApp.Tests.csproj -->
<ItemGroup>
  <ProjectReference Include="..\MyApp\MyApp.csproj" />
  <ProjectReference Include="..\MyApp.Services\MyApp.Services.csproj" />
  <!-- NO reference to MyApp.Repositories - repositories are not tested -->
</ItemGroup>
```

---

### 1.5. Layered Responsibility

| Layer | Project | Responsibilities |
|---|---|---|
| Presentation | `MyApp` | API Controllers, Middleware, Startup configuration |
| Business Logic | `MyApp.Services` | Business rules, validation, null checking, orchestration |
| Data Access | `MyApp.Repositories` | Database queries, CRUD operations ONLY (no business logic) |
| Domain | `MyApp.Entities` | Database entities (scaffolded from PostgreSQL) |
| DTOs/Models | `MyApp.Repositories/Models` | Request/Response DTOs, custom models |
| Testing | `MyApp.Tests` | Unit tests for Controllers and Services ONLY (no repository tests) |

---

### 1.6. Git Ignore File (Mandatory)

A `.gitignore` file must exist at the solution root. It must include at minimum:

```gitignore
## Build output
bin/
obj/

## Visual Studio files
.vs/

## User-specific files
*.user
*.suo
*.userosscache
*.sln.docstates

## Rider / JetBrains
.idea/
*.DotSettings.user

## OS files
.DS_Store
Thumbs.db

## Environment & secrets
*.env
appsettings.Development.json
secrets.json
```

---

## 2. Entity Scaffolding (Database-First) — Structure Rules

### 2.1. Scaffolding Locations

When scaffolding from PostgreSQL database:

| Artifact | Location | Example |
|---|---|---|
| Entity Classes | `MyApp.Entities/Entities/` | `User.cs`, `Product.cs`, `Order.cs` |
| DbContext | `MyApp.Entities/` (root level) | `MyAppDbContext.cs` |

Example scaffolding command:

```bash
dotnet ef dbcontext scaffold "Server=localhost;Database=myapp;User Id=postgres;Password=xxx;" \
  Npgsql.EntityFrameworkCore.PostgreSQL \
  --output-dir Entities \
  --context-dir . \
  --context MyAppDbContext \
  --force
```

### 2.2. Important Rules

- DO NOT edit scaffolded entity files directly
- DO NOT add business logic to entity classes
- DO NOT create partial classes for entities
- Entities are for database mapping ONLY
- Use DTOs in `Repositories/Models` for data transfer

---

## 3. Models and DTOs Location (CRITICAL)

### 3.1. Where Models MUST Be

ALL Models, DTOs, Request objects, and Response objects MUST be in:

```text
MyApp.Repositories/Models/
```

### 3.2. What Goes in Models Folder

```text
MyApp.Repositories/Models/
├── User/
│   ├── CreateUserRequest.cs
│   ├── UpdateUserRequest.cs
│   ├── UserResponse.cs
│   └── UserListResponse.cs
├── Product/
│   ├── CreateProductRequest.cs
│   ├── UpdateProductRequest.cs
│   ├── ProductResponse.cs
│   └── ProductListResponse.cs
└── Common/
    ├── PaginationRequest.cs
    ├── PaginationResponse.cs
    └── ApiResponse.cs
```

### 3.3. What MUST NOT Exist

The main API project MUST NOT have a Models folder:

```text
MyApp/
├── Controllers/       Allowed
├── Middleware/        Allowed
├── Models/            FORBIDDEN - DELETE THIS FOLDER
├── DTOs/              FORBIDDEN - DELETE THIS FOLDER
└── Program.cs         Allowed
```

---

## 4. Test Project Structure

### 4.1. Test Project Location

The test project MUST be at the solution root level, alongside other projects:

```text
MySolution/
├── MyApp/
├── MyApp.Entities/
├── MyApp.Repositories/
├── MyApp.Services/
└── MyApp.Tests/          At root level, not in a subfolder
```

### 4.2. Test Folder Organization

```text
MyApp.Tests/
├── Controllers/
│   ├── UsersControllerTests.cs
│   └── ProductsControllerTests.cs
├── Services/
│   ├── UsersServiceTests.cs
│   └── ProductsServiceTests.cs
└── MyApp.Tests.csproj
```

---

## 5. Example Project File Contents (Structure Only)

### 5.1. MyApp.csproj (Main API)

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <!-- Code Analysis -->
    <PackageReference Include="SonarAnalyzer.CSharp" Version="9.*">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>

    <!-- API Tools -->
    <PackageReference Include="Swashbuckle.AspNetCore" Version="6.*" />
    <PackageReference Include="FluentValidation.AspNetCore" Version="11.*" />

    <!-- Logging -->
    <PackageReference Include="Serilog.AspNetCore" Version="8.*" />

    <!-- Mapping -->
    <PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" Version="12.*" />

    <!-- Authentication -->
    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.*" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\MyApp.Services\MyApp.Services.csproj" />
    <ProjectReference Include="..\MyApp.Repositories\MyApp.Repositories.csproj" />
  </ItemGroup>

</Project>
```

### 5.2. MyApp.Services.csproj

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="AutoMapper" Version="12.*" />
    <PackageReference Include="FluentValidation" Version="11.*" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\MyApp.Repositories\MyApp.Repositories.csproj" />
  </ItemGroup>

</Project>
```

### 5.3. MyApp.Repositories.csproj

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.*" />
    <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="8.*" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\MyApp.Entities\MyApp.Entities.csproj" />
  </ItemGroup>

</Project>
```

### 5.4. MyApp.Entities.csproj

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.*" />
    <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="8.*" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.*">
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.*">
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
  </ItemGroup>

</Project>
```

### 5.5. MyApp.Tests.csproj

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.*" />
    <PackageReference Include="xunit" Version="2.*" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.*">
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
    <PackageReference Include="Moq" Version="4.*" />
    <PackageReference Include="FluentAssertions" Version="6.*" />
    <PackageReference Include="coverlet.collector" Version="6.*">
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
    <PackageReference Include="coverlet.msbuild" Version="6.*">
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\MyApp\MyApp.csproj" />
    <ProjectReference Include="..\MyApp.Services\MyApp.Services.csproj" />
  </ItemGroup>

</Project>
```

---

## 6. API Standards

### 6.1. URL Structure

```text
Base: https://api.domain.com/api/v1

/api/v1/products              // Collection
/api/v1/products/{id}         // Single resource
/api/v1/products/{id}/orders  // Nested resource
```

Rules:
- Always version APIs (`/api/v1`)
- Use plural nouns
- Use HTTP methods (GET, POST, PUT, DELETE, PATCH)
- Use path params for IDs, query params for filters
- All collection endpoints must support pagination
- Default page size must be enforced (10-50 items)
- Sorting and filtering via query parameters only
- Idempotency required for POST operations where retries are possible

---

### 6.2. HTTP Status Codes

| Code | Usage |
|---|---|
| 200 | Successful GET/PUT/PATCH |
| 201 | Resource created (POST) |
| 204 | Successful DELETE or no content |
| 400 | Bad request/validation error |
| 401 | Unauthorized (authentication required) |
| 403 | Forbidden (insufficient permissions) |
| 404 | Not found |
| 409 | Conflict (duplicate resource) |
| 422 | Unprocessable entity (validation failed) |
| 429 | Too many requests (rate limit exceeded) |
| 500 | Server error |
| 503 | Service unavailable |

---

### 6.3. Standard Response Format

- Success Example (201 Created):
  ```json
  {
    "statusCode": 201,
    "success": true,
    "message": "Product created successfully.",
    "data": {
      "id": "b1d2c1...8a5f",
      "name": "New Product",
      "price": 49.99
    },
    "errors": null,
    "correlationId": "e46e924d-1dc9-4b40-9b26-abc123def456"
  }
  ```

- Validation Error Example (400 Bad Request):
  ```json
  {
    "statusCode": 400,
    "success": false,
    "message": "Validation failed.",
    "data": null,
    "errors": {
      "code": "VALIDATION_ERROR",
      "details": ["Product name is required.", "Price must be positive."]
    },
    "correlationId": "afd1b8cb-6df1-4232-853c-a105bce987d4"
  }
  ```

- Generic Error Example (500 Internal Server Error):
  ```json
  {
    "statusCode": 500,
    "success": false,
    "message": "Unexpected server error.",
    "data": null,
    "errors": {
      "code": "UNEXPECTED_ERROR",
      "details": ["An error occurred. Please contact support."]
    },
    "correlationId": "acddce3a-0b74-41e1-b893-7c58c49867c7"
  }
  ```

---

## 7. Dependency Flow

```text
┌──────────────────┐
│    MyApp.Tests   │  (Tests Controllers and Services only)
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│      MyApp       │  (Controllers, Middleware)
│  (API Project)   │
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│  MyApp.Services  │  (Business Logic, Validation)
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│MyApp.Repositories│  (Data Access + Models/DTOs)
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│  MyApp.Entities  │  (Database Entities + DbContext)
└──────────────────┘
```

Rules:
- Arrows show allowed dependencies
- No reverse dependencies allowed
- No circular references
- Main API can reference Services AND Repositories (for Models only)

---

## 8. Critical Checklist

Before starting development, verify:
- [ ] Solution follows 3-tier structure
- [ ] Project names follow naming conventions
- [ ] Entities project contains only `Entities/` folder and DbContext at root
- [ ] Repositories/Models folder contains ALL DTOs (no Models in API project)
- [ ] Interfaces and implementations are in separate folders
- [ ] Project references follow dependency chain (no circular refs)
- [ ] Test project is at solution root level (not in subfolder)
- [ ] `.gitignore` file exists at solution root

END OF API PROJECT STRUCTURE DOCUMENT
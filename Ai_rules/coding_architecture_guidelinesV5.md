# .NET Web API Coding Standards

This document defines the mandatory **coding standards** for all .NET Core projects coding standards when using AI tools.

---

## 1. Absolute Rule (Non-Negotiable)

Any add / update prompt MUST automatically trigger and comply with all rules defined in this document.

AI must:
- Generate compliant code
- Update configuration if required
- Add or update unit tests
- Ensure all quality gates pass

If this is not possible, AI must stop and explain why.

---

## 2. Coding Level Requirement (Mandatory)

All generated or updated code MUST be written at a **medium complexity level**.

Definition of medium complexity:
- Prefer clear, step-by-step code over overly compact or advanced patterns
- Avoid clever LINQ expressions when a simple loop is clearer
- Avoid heavy functional chaining, advanced generics, or meta-programming
- Keep methods reasonably small and readable
- Use explicit variable names and intermediate variables when it improves readability
- Prefer straightforward `if` statements over complex expressions
- Prefer simple DTOs and clear mapping profiles

Rules:
- Code MUST be understandable by a typical .NET developer without needing deep framework knowledge
- Do not introduce patterns unless they are already used in the codebase (example: MediatR, CQRS) unless explicitly requested
- Prefer simple services and repositories that follow the 3-tier architecture (as defined in the structure rulebook)

---

## 3. Mandatory Tooling (Always Enforced)

For every .Net Core project, the following must be installed, configured, and enforced automatically:

- SonarAnalyzer.CSharp (Code quality and bug detection)
- Microsoft.CodeAnalysis.NetAnalyzers (Security and performance)
- EditorConfig (Unified code formatting across IDEs)
- Coverlet (Code coverage minimum 80%)

These tools are not optional and must be applied on:
- New code
- Updated code
- Refactored code

---

## 4. Required NuGet Packages (Auto-Managed)

AI must ensure the following packages exist and are correctly configured.

```xml
<!-- Code Analysis & Quality -->
<ItemGroup>
  <PackageReference Include="SonarAnalyzer.CSharp" Version="9.*">
    <PrivateAssets>all</PrivateAssets>
    <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
  </PackageReference>

  <PackageReference Include="Microsoft.CodeAnalysis.NetAnalyzers" Version="8.*">
    <PrivateAssets>all</PrivateAssets>
    <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
  </PackageReference>
</ItemGroup>

<!-- Testing & Coverage -->
<ItemGroup>
  <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.*" />
  <PackageReference Include="xUnit" Version="2.*" />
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

<!-- Validation -->
<ItemGroup>
  <PackageReference Include="FluentValidation.AspNetCore" Version="11.*" />
</ItemGroup>

<!-- Database & Caching (PostgreSQL) -->
<ItemGroup>
  <PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.*" />
  <PackageReference Include="Npgsql.EntityFrameworkCore.PostgreSQL" Version="8.*" />
  <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.*">
    <PrivateAssets>all</PrivateAssets>
  </PackageReference>
  <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.*">
    <PrivateAssets>all</PrivateAssets>
  </PackageReference>
  <PackageReference Include="Microsoft.Extensions.Caching.Memory" Version="8.*" />
  <PackageReference Include="StackExchange.Redis" Version="2.*" />
</ItemGroup>

<!-- Authentication -->
<ItemGroup>
  <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.*" />
  <PackageReference Include="System.IdentityModel.Tokens.Jwt" Version="7.*" />
</ItemGroup>

<!-- Mapping -->
<ItemGroup>
  <PackageReference Include="AutoMapper" Version="12.*" />
  <PackageReference Include="AutoMapper.Extensions.Microsoft.DependencyInjection" Version="12.*" />
</ItemGroup>

<!-- Additional Tools -->
<ItemGroup>
  <PackageReference Include="Swashbuckle.AspNetCore" Version="6.*" />
</ItemGroup>
```

---

## 5. Naming Conventions (Mandatory)

| Component | Convention | Example |
|---|---|---|
| Controllers | Plural + "Controller" | `UsersController`, `ProductsController` |
| Services | Plural + "Service" | `UsersService`, `ProductsService` |
| Repositories | Plural + "Repo" | `UsersRepo`, `ProductsRepo` |
| DTOs | Action + Entity + Request/Response | `CreateUserRequest`, `UserResponse` |
| Interfaces | Prefix with "I" | `IUsersService`, `IUsersRepo` |
| Database Tables | snake_case (PostgreSQL) | `users`, `order_items`, `product_categories` |
| Database Columns | snake_case (PostgreSQL) | `user_id`, `created_at`, `first_name` |

General:
- PascalCase: Classes, methods, properties
- camelCase: Private fields, parameters
- UPPER_CASE: Constants
- snake_case: Database objects (PostgreSQL convention)

---

## 6. Logging Standards — Middleware-First (ILogger Only)

### 6.1. Core Requirement

Logging MUST be centralized in middleware so developers do not need to add logs in every controller or service method.

**CRITICAL:** Use built-in `ILogger<T>` only.

Rules:
- A request logging middleware MUST log:
  - HTTP method, path, query string (when safe), stopwatch, status code etc.
  - Status code
  - Execution time
  - CorrelationId
  - Authenticated user identifier (when available)
- An exception middleware MUST:
  - Catch unhandled exceptions
  - Log exceptions with full context (but never secrets/PII)
  - Return a standard error response

### 6.2. When Method-Level Logs Are Allowed

Method-level logs are allowed only when they add business value, for example:
- A business event (user created, payment processed)
- An external dependency call summary (without secrets)
- A specific branch that is important to audit

Do not add repetitive "start/end method" logs inside every method. Middleware already covers that.

---

## 7. Database Approach (Database-First Only)

### 7.1. Strategy

- PostgreSQL is the mandatory database.
- Database-First approach is REQUIRED for ALL projects — the database is ALWAYS the source of truth.
- Code-First (EF Core Migrations) is STRICTLY FORBIDDEN.
- Hybrid approaches are STRICTLY FORBIDDEN.

No exceptions are permitted. Any deviation requires documented, written approval from the engineering lead and database administrator.

### 7.2. Scaffolding & Generated Code Rules

When scaffolding entities from an existing PostgreSQL database:
- Place all generated artifacts in these locations:
  - `MyApp.Entities/Entities/` — Scaffolded entity classes
  - `MyApp.Entities/` — Scaffolded DbContext (at project root level)
- DO NOT edit generated files directly.
- Keep entities clean and focused on database mapping only.
- NO business logic in entity classes.

Workflow:
1. Scaffold from PostgreSQL database using EF Core Power Tools or dotnet CLI
2. Review scaffolded code
3. Do not add business logic to entity classes
4. Use DTOs in `Repositories/Models` folder for data transfer

### 7.3. Schema Change Rules

Every schema change to PostgreSQL MUST follow this process:

1. DBA or authorized engineer creates the SQL migration script
2. SQL artifact requirements:
   - Must be idempotent (safe to run multiple times without errors)
   - Include `IF EXISTS` / `IF NOT EXISTS` checks
   - Include comments explaining the change
   - Store in version control at: `db/migrations/{YYYYMMDD}_{DescriptiveTitle}.sql`

3. Mandatory documentation in the PR:
   - Summary of schema changes
   - Business justification
   - Database impact analysis (expected rows affected, performance considerations)
   - Rollback plan (with rollback SQL script)
   - Estimated downtime (if any)

4. After schema changes:
   - Re-scaffold entities: `dotnet ef dbcontext scaffold ...`
   - Update DTOs in `Repositories/Models` if new fields/relationships are added
   - Add integration tests to verify schema changes
   - Commit both the SQL artifact and updated scaffolded code

### 7.4. Production Deployment Rules

- Schema changes MUST be applied via an approved, audited DB-change pipeline
- Authorized: DBA or CI/CD automation with proper approvals
- DO NOT rely on application startup to apply production schema changes (e.g., `context.Database.Migrate()` for production is forbidden)
- All production schema changes must be:
  - Reviewed by a DBA
  - Tested in staging environment first
  - Scheduled and monitored
  - Backed by a tested rollback plan

### 7.5. CI/CD Requirements

Every build pipeline must include:

1. SQL artifact generation and storage:
   - Generate idempotent SQL scripts from the scaffolded DbContext
   - Store as CI build artifacts for audit and deployment teams

2. Schema drift detection:
   - Compare live database schema against scaffolded model
   - Alert if discrepancies are detected
   - Fail build if schema is out of sync with entities

3. Integration tests:
   - Run against ephemeral PostgreSQL instance (Testcontainers or Docker)
   - Seed with the same DDL/migrations as production
   - Verify all CRUD operations against actual schema
   - Clean up after tests

Example CI commands:
```bash
dotnet ef dbcontext scaffold "Server=localhost;Database=myapp;User Id=postgres;Password=xxx;" Npgsql.EntityFrameworkCore.PostgreSQL -o Entities -f

dotnet ef migrations script --idempotent -o db/migrations/current.sql

dotnet test --configuration Release
```

### 7.6. Security & Secrets Management

- NEVER store database credentials in code — violations are security breaches
- Development: Use User Secrets (`dotnet user-secrets set "ConnectionStrings:DefaultConnection" "..."`)
- CI/CD: Use environment variables or secure secret management (GitHub Secrets, etc.)
- Production: Use Key Vault / managed secrets service (AWS Secrets Manager, Azure Key Vault, etc.)

Connection strings in configuration:
```csharp
// CORRECT
var connectionString = configuration.GetConnectionString("DefaultConnection");

// FORBIDDEN
var connectionString = "Server=prod-db;User Id=admin;Password=MyPassword123;";
```

---

## 8. Security & Authentication (Coding Rules)

- JWT-based authentication (Bearer token)
- Role-Based Access Control (RBAC)
- Passwords hashed (BCrypt/Argon2)
- No credentials in code (use User Secrets/Key Vault)
- Connection strings in environment variables
- Rate limiting (.Net RateLimiter / API Gateway)
- Account lockout on repeated failures (5 attempts = 15 min lockout)
- HTTPS only in production
- CORS policy properly configured
- SQL injection prevention (parameterized queries only)
- XSS protection (input validation and output encoding)

---

## 9. CORS (Mandatory)

**Current requirement:** Allow all sites/origins for now.

Rules:
- Configure CORS at application startup.
- Allow any origin, any header, any method.
- Keep the configuration centralized (startup) and do not duplicate it in controllers.
- This is a temporary policy and must be revisited before production hardening.

---

## 10. Exception Handling (Global Middleware)

- Centralized exception handling
- Map exceptions to HTTP status codes
- Never expose stack traces to clients
- Log full details internally using `ILogger<T>`
- Return standard error format
- Error responses must align with RFC 7807 (Problem Details)

---

## 11. Testing Requirements

### 11.1. Coverage
- Overall Minimum 80% coverage (enforced)
- Controllers: Test all endpoints (success and failure scenarios)
- Services: Test all business logic branches
- Repositories: NO TESTING REQUIRED (data access layer testing is optional)
- Validators: Test all validation rules

### 11.2. Tools
- xUnit (testing framework)
- Moq (mocking)
- FluentAssertions (assertions)
- Coverlet (coverage)

---

## 12. AutoMapper Usage (Mandatory)

- AutoMapper must be used for all object-to-object mapping
- Create mapping profiles for each domain area
- DO NOT write manual mapping code

---

## 13. Repository Layer Rules (Coding)

### 13.1. Responsibilities
Repositories are ONLY responsible for data access operations:
- Execute database queries
- Return raw data or entities
- NO business logic
- NO validation
- NO null checking
- NO exception handling (let exceptions bubble up to service layer)

All validation, null checking, and business logic MUST be in the Service layer.

---

## 14. Service Layer Rules (Coding)

### 14.1. Responsibilities
Services are responsible for:
- All business logic
- All validation (including null checks)
- Exception handling for business rules
- Orchestrating multiple repository calls
- Data transformation using AutoMapper

---

## 15. AI Workflow (Automated)

When AI receives a prompt to create, add, update, or refactor code:

### 15.1. Initialization Phase

1. Check rulebook compliance
   - Verify the request aligns with all rules in this document
   - Flag any conflicts or impossibilities

2. Confirm database strategy
   - Assert: Database-First with PostgreSQL ONLY
   - Confirm database schema exists and is accessible
   - No Code-First or hybrid approaches are permitted

### 15.2. Code Generation Phase

3. Generate compliant code
   - Implement Services with business logic and validation
   - Implement Repositories with ONLY data access (no business logic)
   - Generate DTOs in `Repositories/Models` folder
   - Create AutoMapper profiles
   - Generate validation rules using FluentValidation
   - Implement logging primarily via middleware (request logging + exception handling) using `ILogger<T>`
   - Configure CORS to allow all origins (temporary policy)

4. Add/update comprehensive unit tests
   - Controllers: Happy path + error scenarios
   - Services: All business logic branches
   - Repositories: NO TESTS REQUIRED
   - Validators: All validation rules
   - Target: 80%+ code coverage

### 15.3. Quality Assurance Phase

5. Run mandatory quality checks:
   ```bash
   dotnet build /p:TreatWarningsAsErrors=true

   dotnet format --verify-no-changes

   dotnet test /p:CollectCoverage=true /p:CoverageReportFormat=cobertura /p:Threshold=80

   dotnet list package --vulnerable
   ```

### 15.4. Reporting Phase

6. Report results:
   - All checks passed: Provide generated code with confidence
   - Any check failed: Stop immediately, explain the failure with details

### 15.5. Failure Handling

If any step fails:
- STOP immediately — do not continue
- Explain the failure with specific error details and line numbers
- Suggest actionable fixes
- Wait for human approval before proceeding

Example failure response:
```text
BUILD FAILED

Test Coverage Below Threshold:
  - Current coverage: 75%
  - Required: 80%
  - Missing coverage:
    * UsersService.ValidateUser() branch for null user

FIX: Add test case for null user validation in UsersServiceTests.cs

Waiting for your approval to proceed...
```

---

## 16. Code Quality Rules

### 16.1. Must Have:
- XML docs for all public APIs
- Dependency injection (no `new` for services/repos)
- Proper error handling in Services and Controllers
- SOLID principles
- Async/await for I/O operations
- Proper disposal of IDisposable resources (using statements)
- Thread-safe code where necessary
- AutoMapper for all object mapping

### 16.2. Forbidden:
- `#pragma warning disable` without documented justification
- Magic strings/numbers (use constants or enums)
- Empty catch blocks
- Direct DB access in controllers
- Hardcoded connection strings or secrets
- `Task.Wait()` or `Task.Result` (use await)
- String concatenation for SQL queries
- Business logic in Repositories
- Validation in Repositories
- Null checking in Repositories
- Manual object mapping (use AutoMapper)
- CancellationToken usage (removed from all methods)

### 16.3. Code Quality Tools Summary

| Tool | Purpose | Severity |
|---|---|---|
| SonarAnalyzer.CSharp | Code smells, bugs, vulnerabilities, maintainability | Warning/Error |
| Microsoft.CodeAnalysis.NetAnalyzers | Performance, security, design best practices | Warning/Error |
| EditorConfig | Cross-IDE formatting enforcement | N/A |
| Coverlet | Code coverage measurement | Must be 80% or higher |

---

## 17. Final Checklist

Before deploying or committing code, verify:

- [ ] All analyzer warnings resolved (0 warnings)
- [ ] Code coverage 80% or higher
- [ ] Database-First approach with PostgreSQL implemented (Code-First forbidden)
- [ ] AutoMapper configured with mapping profiles
- [ ] Repositories contain ONLY data access logic (no validation, no null checking, no business logic)
- [ ] Business logic and validation in Services layer only
- [ ] DTOs defined in `Repositories/Models` folder ONLY (not in main API project)
- [ ] FluentValidation on all request DTOs
- [ ] Logging via middleware using built-in `ILogger<T>` (no Serilog)
- [ ] JWT authentication implemented
- [ ] Global exception middleware added
- [ ] Standard error responses align with RFC 7807
- [ ] Request/response logging is handled primarily via middleware (avoid repetitive per-method logs)
- [ ] Controllers and Services tested (Repositories NOT tested)
- [ ] Connection strings secured (User Secrets/Key Vault)
- [ ] No security vulnerabilities detected
- [ ] API versioning implemented (`/api/v1`)
- [ ] Rate limiting configured
- [ ] CORS configured to allow all origins (temporary policy)

END OF CODING STANDARDS DOCUMENT
# Enterprise CODEX API

A .NET Core 9 Minimal API for managing hierarchical categories and subcategories with Entra ID (Azure AD) authentication.

## Features

- **.NET Core 9 Minimal API** - Modern, lightweight API framework
- **Entra ID Authentication** - Secure authentication using Microsoft Entra ID (formerly Azure AD)
- **Swagger/OpenAPI** - Interactive API documentation
- **CORS** - Cross-Origin Resource Sharing support
- **Structured Logging** - Using Serilog with console and file outputs
- **Hierarchical Categories** - Support for root categories and n-level nested subcategories

## Architecture

### Models

- **Category** - Root category with code, name, description, and collection of subcategories
- **SubCategory** - Subcategory with support for nested hierarchy (n-levels deep)

### Key Endpoints

#### Categories
- `GET /api/categories` - Get all categories
- `GET /api/categories/{id}` - Get category by ID
- `GET /api/categories/code/{code}` - Get category by code
- `GET /api/categories/{id}/full` - Get category with all nested subcategories
- `POST /api/categories` - Create new category
- `PUT /api/categories/{id}` - Update category
- `DELETE /api/categories/{id}` - Delete category

#### SubCategories
- `GET /api/categories/{categoryId}/subcategories` - Get all subcategories for a category
- `GET /api/subcategories/{id}` - Get subcategory by ID
- `GET /api/subcategories/{id}/nested` - Get nested subcategories
- `POST /api/subcategories` - Create new subcategory
- `PUT /api/subcategories/{id}` - Update subcategory
- `DELETE /api/subcategories/{id}` - Delete subcategory

#### Health
- `GET /health` - Health check endpoint

## Configuration

### Entra ID Setup

1. Register an application in Azure Portal (Entra ID)
2. Configure API permissions and expose an API
3. Update `appsettings.json` with your Entra ID configuration:

```json
{
  "EntraId": {
    "Instance": "https://login.microsoftonline.com/",
    "TenantId": "YOUR_TENANT_ID",
    "ClientId": "YOUR_CLIENT_ID",
    "Audience": "api://YOUR_CLIENT_ID"
  }
}
```

### CORS Configuration

Update the `Cors:AllowedOrigins` section in `appsettings.json`:

```json
{
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:3000",
      "https://yourfrontend.azurewebsites.net"
    ]
  }
}
```

## Running the Application

### Prerequisites

- .NET 9 SDK
- Azure Entra ID tenant (for authentication)

### Build and Run

```bash
cd EnterpriseCodex.Api
dotnet restore
dotnet build
dotnet run
```

The API will be available at:
- HTTPS: `https://localhost:7001`
- HTTP: `http://localhost:5001`

### Access Swagger UI

Navigate to: `https://localhost:7001/swagger`

## Authentication

All API endpoints (except `/health`) require authentication. Use the Swagger UI to authenticate with your Entra ID credentials.

## Logging

Logs are written to:
- Console output
- File: `logs/enterprisecodex-{date}.txt` (rolling daily)

## Sample Data

The API includes seed data with:
- 2 root categories (Technology, Finance)
- Multiple subcategories with nested hierarchy

## Project Structure

```
EnterpriseCodex.Api/
├── Models/
│   ├── Category.cs
│   ├── SubCategory.cs
│   └── DTOs/
│       ├── CategoryRequestDto.cs
│       └── SubCategoryRequestDto.cs
├── Services/
│   ├── ICodexService.cs
│   └── CodexService.cs
├── Program.cs
├── appsettings.json
└── EnterpriseCodex.Api.csproj
```

## Future Enhancements

- Database integration (Entity Framework Core)
- Caching layer (Redis)
- Unit and integration tests
- API versioning
- Rate limiting
- Advanced authorization (role-based, policy-based)
- Audit logging
- GraphQL support

## License

Copyright © 2024 Enterprise CODEX Team

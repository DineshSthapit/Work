using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using Microsoft.OpenApi.Models;
using Serilog;
using EnterpriseCodex.Api.Services;
using EnterpriseCodex.Api.Models;
using EnterpriseCodex.Api.Models.DTOs;
using System.Security.Claims;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/enterprisecodex-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Starting Enterprise CODEX API");

    var builder = WebApplication.CreateBuilder(args);

    // Add Serilog
    builder.Host.UseSerilog();

    // Add services to the container
    builder.Services.AddSingleton<ICodexService, CodexService>();

    // Configure Entra ID Authentication
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("EntraId"));

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("RequireAuthenticatedUser", policy =>
        {
            policy.RequireAuthenticatedUser();
        });
    });

    // Configure CORS
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });

        options.AddPolicy("AllowSpecificOrigins", policy =>
        {
            var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
            policy.WithOrigins(allowedOrigins)
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        });
    });

    // Configure Swagger/OpenAPI
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Enterprise CODEX API",
            Version = "v1",
            Description = "API for managing hierarchical categories and subcategories in Enterprise CODEX system",
            Contact = new OpenApiContact
            {
                Name = "Enterprise CODEX Team",
                Email = "support@enterprisecodex.com"
            }
        });

        // Add JWT authentication to Swagger
        c.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.OAuth2,
            Flows = new OpenApiOAuthFlows
            {
                Implicit = new OpenApiOAuthFlow
                {
                    AuthorizationUrl = new Uri($"https://login.microsoftonline.com/{builder.Configuration["EntraId:TenantId"]}/oauth2/v2.0/authorize"),
                    TokenUrl = new Uri($"https://login.microsoftonline.com/{builder.Configuration["EntraId:TenantId"]}/oauth2/v2.0/token"),
                    Scopes = new Dictionary<string, string>
                    {
                        { $"api://{builder.Configuration["EntraId:ClientId"]}/access_as_user", "Access API as user" }
                    }
                }
            }
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "oauth2" }
                },
                new[] { $"api://{builder.Configuration["EntraId:ClientId"]}/access_as_user" }
            }
        });
    });

    var app = builder.Build();

    // Configure the HTTP request pipeline
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Enterprise CODEX API v1");
            c.OAuthClientId(builder.Configuration["EntraId:ClientId"]);
            c.OAuthUsePkce();
        });
    }

    app.UseHttpsRedirection();
    app.UseCors("AllowSpecificOrigins");
    app.UseAuthentication();
    app.UseAuthorization();

    // Helper method to get user identity
    string GetUserIdentity(ClaimsPrincipal user)
    {
        return user.Identity?.Name ?? user.FindFirst(ClaimTypes.Email)?.Value ?? "Anonymous";
    }

    // ========== Category Endpoints ==========

    app.MapGet("/api/categories", async (ICodexService codexService, bool includeInactive = false) =>
    {
        var categories = await codexService.GetAllCategoriesAsync(includeInactive);
        return Results.Ok(categories);
    })
    .WithName("GetAllCategories")
    .WithTags("Categories")
    .Produces<IEnumerable<Category>>(200)
    .RequireAuthorization("RequireAuthenticatedUser");

    app.MapGet("/api/categories/{id:guid}", async (Guid id, ICodexService codexService) =>
    {
        var category = await codexService.GetCategoryByIdAsync(id);
        return category is not null ? Results.Ok(category) : Results.NotFound(new { message = $"Category with ID {id} not found" });
    })
    .WithName("GetCategoryById")
    .WithTags("Categories")
    .Produces<Category>(200)
    .Produces(404)
    .RequireAuthorization("RequireAuthenticatedUser");

    app.MapGet("/api/categories/code/{code}", async (string code, ICodexService codexService) =>
    {
        var category = await codexService.GetCategoryByCodeAsync(code);
        return category is not null ? Results.Ok(category) : Results.NotFound(new { message = $"Category with code '{code}' not found" });
    })
    .WithName("GetCategoryByCode")
    .WithTags("Categories")
    .Produces<Category>(200)
    .Produces(404)
    .RequireAuthorization("RequireAuthenticatedUser");

    app.MapGet("/api/categories/{id:guid}/full", async (Guid id, ICodexService codexService) =>
    {
        var category = await codexService.GetCategoryWithAllSubCategoriesAsync(id);
        return category is not null ? Results.Ok(category) : Results.NotFound(new { message = $"Category with ID {id} not found" });
    })
    .WithName("GetCategoryWithAllSubCategories")
    .WithTags("Categories")
    .Produces<Category>(200)
    .Produces(404)
    .WithDescription("Get a category with all its subcategories in hierarchical structure")
    .RequireAuthorization("RequireAuthenticatedUser");

    app.MapPost("/api/categories", async (CategoryRequestDto categoryDto, ICodexService codexService, ClaimsPrincipal user) =>
    {
        var userIdentity = GetUserIdentity(user);
        var category = await codexService.CreateCategoryAsync(categoryDto, userIdentity);
        return Results.Created($"/api/categories/{category.Id}", category);
    })
    .WithName("CreateCategory")
    .WithTags("Categories")
    .Produces<Category>(201)
    .Produces(400)
    .RequireAuthorization("RequireAuthenticatedUser");

    app.MapPut("/api/categories/{id:guid}", async (Guid id, CategoryRequestDto categoryDto, ICodexService codexService, ClaimsPrincipal user) =>
    {
        var userIdentity = GetUserIdentity(user);
        var category = await codexService.UpdateCategoryAsync(id, categoryDto, userIdentity);
        return category is not null ? Results.Ok(category) : Results.NotFound(new { message = $"Category with ID {id} not found" });
    })
    .WithName("UpdateCategory")
    .WithTags("Categories")
    .Produces<Category>(200)
    .Produces(404)
    .RequireAuthorization("RequireAuthenticatedUser");

    app.MapDelete("/api/categories/{id:guid}", async (Guid id, ICodexService codexService) =>
    {
        var result = await codexService.DeleteCategoryAsync(id);
        return result ? Results.NoContent() : Results.NotFound(new { message = $"Category with ID {id} not found" });
    })
    .WithName("DeleteCategory")
    .WithTags("Categories")
    .Produces(204)
    .Produces(404)
    .RequireAuthorization("RequireAuthenticatedUser");

    // ========== SubCategory Endpoints ==========

    app.MapGet("/api/categories/{categoryId:guid}/subcategories", async (Guid categoryId, ICodexService codexService, bool includeInactive = false) =>
    {
        var subCategories = await codexService.GetSubCategoriesByCategoryIdAsync(categoryId, includeInactive);
        return Results.Ok(subCategories);
    })
    .WithName("GetSubCategoriesByCategory")
    .WithTags("SubCategories")
    .Produces<IEnumerable<SubCategory>>(200)
    .RequireAuthorization("RequireAuthenticatedUser");

    app.MapGet("/api/subcategories/{id:guid}", async (Guid id, ICodexService codexService) =>
    {
        var subCategory = await codexService.GetSubCategoryByIdAsync(id);
        return subCategory is not null ? Results.Ok(subCategory) : Results.NotFound(new { message = $"SubCategory with ID {id} not found" });
    })
    .WithName("GetSubCategoryById")
    .WithTags("SubCategories")
    .Produces<SubCategory>(200)
    .Produces(404)
    .RequireAuthorization("RequireAuthenticatedUser");

    app.MapGet("/api/subcategories/{id:guid}/nested", async (Guid id, ICodexService codexService) =>
    {
        var nestedSubCategories = await codexService.GetNestedSubCategoriesAsync(id);
        return Results.Ok(nestedSubCategories);
    })
    .WithName("GetNestedSubCategories")
    .WithTags("SubCategories")
    .Produces<IEnumerable<SubCategory>>(200)
    .WithDescription("Get all nested subcategories for a parent subcategory")
    .RequireAuthorization("RequireAuthenticatedUser");

    app.MapPost("/api/subcategories", async (SubCategoryRequestDto subCategoryDto, ICodexService codexService, ClaimsPrincipal user) =>
    {
        var userIdentity = GetUserIdentity(user);
        var subCategory = await codexService.CreateSubCategoryAsync(subCategoryDto, userIdentity);
        return Results.Created($"/api/subcategories/{subCategory.Id}", subCategory);
    })
    .WithName("CreateSubCategory")
    .WithTags("SubCategories")
    .Produces<SubCategory>(201)
    .Produces(400)
    .RequireAuthorization("RequireAuthenticatedUser");

    app.MapPut("/api/subcategories/{id:guid}", async (Guid id, SubCategoryRequestDto subCategoryDto, ICodexService codexService, ClaimsPrincipal user) =>
    {
        var userIdentity = GetUserIdentity(user);
        var subCategory = await codexService.UpdateSubCategoryAsync(id, subCategoryDto, userIdentity);
        return subCategory is not null ? Results.Ok(subCategory) : Results.NotFound(new { message = $"SubCategory with ID {id} not found" });
    })
    .WithName("UpdateSubCategory")
    .WithTags("SubCategories")
    .Produces<SubCategory>(200)
    .Produces(404)
    .RequireAuthorization("RequireAuthenticatedUser");

    app.MapDelete("/api/subcategories/{id:guid}", async (Guid id, ICodexService codexService) =>
    {
        var result = await codexService.DeleteSubCategoryAsync(id);
        return result ? Results.NoContent() : Results.NotFound(new { message = $"SubCategory with ID {id} not found" });
    })
    .WithName("DeleteSubCategory")
    .WithTags("SubCategories")
    .Produces(204)
    .Produces(404)
    .RequireAuthorization("RequireAuthenticatedUser");

    // ========== Health Check Endpoint ==========

    app.MapGet("/health", () => Results.Ok(new
    {
        status = "Healthy",
        timestamp = DateTime.UtcNow,
        service = "Enterprise CODEX API",
        version = "1.0.0"
    }))
    .WithName("HealthCheck")
    .WithTags("Health")
    .Produces(200)
    .AllowAnonymous();

    Log.Information("Enterprise CODEX API configured successfully");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

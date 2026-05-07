using ApiProductos.Helpers;
using ApiProductos.Middlewares;
using ApiProductos.Repositories;
using ApiProductos.Services;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);



// ==========================================
// Controllers
// ==========================================
builder.Services.AddControllers();



// ==========================================
// Logs en consola
// ==========================================
builder.Logging.ClearProviders();
builder.Logging.AddConsole();



// ==========================================
// JWT KEY
// ==========================================
var jwtKey =
    "MI_CLAVE_SUPER_SEGURA_2026_API_PRODUCTOS_123456";



// ==========================================
// Swagger + XML + JWT
// ==========================================
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    // ==========================================
    // Swagger General
    // ==========================================
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Gestión de Productos",
        Version = "v1",
        Description =
        "API profesional con JWT, roles, filtros y seguridad"
    });

    // ==========================================
    // XML Comentarios
    // ==========================================
    var xmlFile =
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

    var xmlPath =
        Path.Combine(AppContext.BaseDirectory, xmlFile);

    c.IncludeXmlComments(xmlPath);

    // ==========================================
    // JWT en Swagger
    // ==========================================
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description =
        "Ingrese el token JWT.\n\nEjemplo:\nBearer eyJhbGciOiJIUzI1NiIs...",

        Name = "Authorization",

        In = ParameterLocation.Header,

        Type = SecuritySchemeType.Http,

        Scheme = "bearer",

        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },

            Array.Empty<string>()
        }
    });
});



// ==========================================
// JWT Authentication
// ==========================================
builder.Services
.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)

.AddJwtBearer(options =>
{
    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = false,

            ValidateAudience = false,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,

            ClockSkew = TimeSpan.Zero,

            IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey))
        };

    // ==========================================
    // Respuestas personalizadas
    // ==========================================
    options.Events = new JwtBearerEvents
    {
        // ❌ NO LOGUEADO
        OnChallenge = async context =>
        {
            context.HandleResponse();

            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";

            var response =
                ApiResponse<string>.Fail(
                    "Acceso denegado",
                    new List<string>
                    {
                        "Debes iniciar sesión para acceder"
                    });

            await context.Response.WriteAsJsonAsync(response);
        },

        // ❌ SIN PERMISOS
        OnForbidden = async context =>
        {
            context.Response.StatusCode = 403;
            context.Response.ContentType = "application/json";

            var response =
                ApiResponse<string>.Fail(
                    "Sin permisos",
                    new List<string>
                    {
                        "No tienes permisos para esta acción"
                    });

            await context.Response.WriteAsJsonAsync(response);
        }
    };
});



// ==========================================
// Autorización
// ==========================================
builder.Services.AddAuthorization();



// ==========================================
// Inyección de dependencias
// ==========================================

// 📦PRODUCTOS
builder.Services.AddScoped<IProductoRepository,
    ProductoRepository>();

builder.Services.AddScoped<IProductoService,
    ProductoService>();


// 👤 USUARIOS
builder.Services.AddScoped<IUsuarioRepository,
    UsuarioRepository>();

builder.Services.AddScoped<IUsuarioService,
    UsuarioService>();


// 🔐 AUTH
builder.Services.AddScoped<AuthService>();



// ==========================================
// App
// ==========================================
var app = builder.Build();



// ==========================================
// Middleware Global De Errores
// ==========================================
app.UseMiddleware<ErrorMiddleware>();



// ==========================================
// Swagger
// ==========================================
app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.DocumentTitle = "API Productos PRO";

    c.SwaggerEndpoint(
        "/swagger/v1/swagger.json",
        "🚀 API Productos PRO v1");

    // Mantener Login
    c.ConfigObject.PersistAuthorization = true;
});



// ==========================================
// HTTPS
// ==========================================
app.UseHttpsRedirection();



// ==========================================
// Authentication / Authorization
// ==========================================
app.UseAuthentication();

app.UseAuthorization();



// ==========================================
// Map Controllers
// ==========================================
app.MapControllers();



// ==========================================
// 🚀 Run
// ==========================================
app.Run();
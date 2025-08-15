using ASP.NET_6_CORE_WEB_API_REST.Servicios;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
// Crear el constructor de la aplicación web

// Nuevo servicio para la inyección de dependencias del Servicio de API
builder.Services.AddScoped<IServicio_API, Servicio_API>(); // Inyección de la interfaz con la implementación del servicio para ser utilizada en cualquier controlador

// Configuración del servicio de autenticación

// Obtener la clave secreta desde el archivo de configuración (appsettings.json)
builder.Configuration.AddJsonFile("appsettings.json");
var secretKey = builder.Configuration.GetSection("API_Settings").GetSection("secretKey").ToString(); // Obtener la llave secreta
var keyBytes = Encoding.UTF8.GetBytes(secretKey); // Convertir la llave en bytes

// Implementar JWT (JSON Web Token)
builder.Services.AddAuthentication(config =>
{
    config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(config => // Configurar las propiedades de JWT
{
    config.RequireHttpsMetadata = false;
    config.SaveToken = true;
    config.TokenValidationParameters = new TokenValidationParameters // Configurar los parámetros de validación del token
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ValidateIssuer = false,
        ValidateAudience = false,
    };
});

builder.Services.AddControllers(); // Agregar el servicio de controladores
// Obtener más información sobre la configuración de Swagger/OpenAPI en https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer(); // Agregar el servicio de explorador de API Endpoints
builder.Services.AddSwaggerGen(c => // Agregar el servicio de generación de Swagger/OpenAPI
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter into field the word 'Bearer' followed by a space and the JWT value",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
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
            new string[] { }
        }
    });
}); 

var app = builder.Build(); // Construir la aplicación

// Configurar el pipeline de solicitudes HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // Habilitar Swagger en entorno de desarrollo
    app.UseSwaggerUI(c => // Habilitar la interfaz de usuario de Swagger en entorno de desarrollo
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
    }); 
    app.UseExceptionHandler("/Home/Error"); // Manejar excepciones en el controlador Home/Error
}
app.UseStaticFiles(); // Servir archivos estáticos

app.UseRouting(); // Habilitar el enrutamiento

app.UseHttpsRedirection(); // Redireccionar a HTTPS

app.UseAuthentication(); // Habilitar la autenticación

app.UseAuthorization(); // Habilitar la autorización

app.MapControllers(); // Mapear los controladores

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{Id?}"); // Configurar la ruta por defecto

app.Run(); // Ejecutar la aplicación

using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar CORS (Permitir conexión desde Angular)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // Puerto por defecto de Angular
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// 2. Añadir Swagger: requiere instalar Swashbuckle.AspNetCore (NuGet)
//    Asegúrate de ejecutar: dotnet add package Swashbuckle.AspNetCore --version 6.5.0
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "loginSimple API",
        Version = "v1"
    });
});

// 3. Configuración simple de JWT (Clave secreta harcodeada para el ejemplo)
var key = Encoding.ASCII.GetBytes("ESTA_ES_UNA_CLAVE_MUY_SECRETA_Y_LARGA_PARA_SEGURIDAD");

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = false;
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

var app = builder.Build();

// Configurar el pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 3. Activar CORS y Auth
app.UseCors("AngularPolicy");
app.UseAuthentication(); // Validar quién es
app.UseAuthorization();  // Validar qué puede hacer

app.MapControllers();

app.Run();

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProyectoZOGLEY.Custom;
using ProyectoZOGLEY.Data;
using ProyectoZOGLEY.Services;
using System.Security.Claims;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Entity Framework
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// CREACION DE INYECCIONES DE DEPENDENCIAS LA CARPETA SERVICES Y CUSTOM
builder.Services.AddSingleton<Utilidades>();
builder.Services.AddScoped<UserInfoService>();
builder.Services.AddScoped<UsuarioRegistradoService>();

// JWT Authentication Configuration
builder.Services.AddAuthentication(config =>
{
    config.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    config.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})

// Configuracion de JWT Bearer

.AddJwtBearer(config =>
{

    config.RequireHttpsMetadata = false;

    // Guarda el token en el contexto de autenticación
    // para poder recuperarlo más adelante si se necesita.
    config.SaveToken = true;

    config.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,

        // Llave utilizada para verificar el token (debe ser la misma al generarlo).
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
        ),

        ValidateIssuer = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],

        ValidateAudience = true,

        // Especifica la audiencia válida (obtenida del appsettings.json).
        ValidAudience = builder.Configuration["Jwt:Audience"],

        // Valida que el token no esté expirado.
        ValidateLifetime = true,

        // Permite 5 minutos de tolerancia por desfases de reloj
        // antes de considerar un token expirado.
        ClockSkew = TimeSpan.FromMinutes(5),

        // Indica qué claim del token representa el rol del usuario
        // para usarlo con autorizaciones basadas en roles.
        RoleClaimType = ClaimTypes.Role
    };
});


/// <summary>
/// Añadimos politicas de autorizacion para los diferentes roles de usuario ya sean el admin o el cliente
/// </summary>
builder.Services.AddAuthorization(opciones=>
{
    opciones.AddPolicy("SoloAdmin", policy => policy.RequireRole("Admin"));
    opciones.AddPolicy("SoloCliente", policy => policy.RequireRole("Cliente"));
}
);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

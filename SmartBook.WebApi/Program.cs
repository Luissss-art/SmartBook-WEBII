using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SmartBook.Domain.Interfaces.Clientes;
using SmartBook.Domain.Interfaces.Usuarios;
using SmartBook.Domain.Interfaces.Libros;
using SmartBook.Domain.Interfaces.Inventarios;
using SmartBook.Domain.Interfaces.Ventas;
using SmartBook.Domain.Interfaces.Autenticacion;
using SmartBook.Persistence.Repositories;
using SmartBook.Persistence.Repositories.Inventarios;
using SmartBook.Persistence.Repositories.Ingresos;
using SmartBook.Persistence.Repositories.Interface;
using SmartBook.Persistence.Repositories.Ventas;
using SmartBook.Persistence.Repositories.Autenticacion;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

string connectionString = builder.Configuration.GetConnectionString("BdSmartBook");

builder.Services.AddSingleton(connectionString);


builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<SmartBook.Application.Services.ClienteService>();

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<SmartBook.Application.Services.UsuarioService>();

builder.Services.AddScoped<SmartBook.Application.Services.EmailService>();

builder.Services.AddScoped<ILibroRepository, LibroRepository>();
builder.Services.AddScoped<SmartBook.Application.Services.LibroService>();

builder.Services.AddScoped<IInventarioRepository, InventarioRepository>();
builder.Services.AddScoped<SmartBook.Application.Services.Inventarios.InventarioService>();

builder.Services.AddScoped<IIngresoRepository, IngresoRepository>();
builder.Services.AddScoped<SmartBook.Application.Services.Ingresos.IngresoService>();

builder.Services.AddScoped<IVentaRepository, VentaRepository>();
builder.Services.AddScoped<SmartBook.Application.Services.Ventas.VentaService>();

builder.Services.AddScoped<IAutenticacionRepository, AutenticacionRepository>();
builder.Services.AddScoped<SmartBook.Application.Services.Autenticacion.AutenticacionService>();



// 4. Configurar JWT
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
    };
});


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SmartBook API",
        Version = "v1"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Ingrese: Bearer {token}",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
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

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.Use(async (context, next) =>
{
    var logger = context.RequestServices
                        .GetRequiredService<ILoggerFactory>()
                        .CreateLogger("Audit");

    string? usuario = context.User.Claims
        .FirstOrDefault(c => c.Type == "Identificacion")?.Value ?? "Anónimo";

    logger.LogInformation(
        $"[AUDITORÍA] Usuario:{usuario} - Acción:{context.Request.Method} {context.Request.Path} - Fecha:{DateTime.Now}"
    );

    await next();
});

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.ContentType = "application/json";

        var exceptionHandler = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();

        if (exceptionHandler?.Error is SmartBook.Domain.Exceptions.BussinesRuleException bre)
        {
            
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync($"{{ \"error\": \"{bre.Message}\" }}");
        }
        else
        {
            
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync("{ \"error\": \"Ocurrió un error interno en el servidor\" }");
        }
    });
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
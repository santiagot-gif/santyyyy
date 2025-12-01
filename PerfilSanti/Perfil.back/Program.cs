using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Perfil.back.Data;

var builder = WebApplication.CreateBuilder(args);

// 🧱 Configurar EF y controladores (configuramos JSON para evitar ciclos)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Ignorar ciclos al serializar (evita excepción por referencia circular)
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ✅ Habilitar CORS para el Frontend Blazor
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFront",
        policy =>
        {
            policy.WithOrigins("http://santyyyyy-001-site1.stempurl.com")


            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
        });
});

// 🗄️ Configurar conexión a la base de datos
builder.Services.AddDbContext<CarlosSantiagoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CarlosSantiagoContext")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// CORS antes de Authorization y MapControllers
app.UseCors("AllowFront");

app.UseAuthorization();

app.MapControllers();

app.Run();

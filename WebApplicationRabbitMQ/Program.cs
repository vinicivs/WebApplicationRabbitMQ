using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using WebApplicationRabbitMQ.Data;
using WebApplicationRabbitMQ.Models;
using WebApplicationRabbitMQ.Services;

var builder = WebApplication.CreateBuilder(args);

// Adicionar Banco de Dados - PostgreSQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Adicionar o serviço RabbitMqPublisher como singleton
builder.Services.AddSingleton<RabbitMqPublisher>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Habilite a interface do Scalar
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// ========== CREATE ==========
app.MapPost("/cep", async (Cep cep, ApplicationDbContext db, RabbitMqPublisher publisher) =>
{
    db.Cep.Add(cep);
    await db.SaveChangesAsync();

    await publisher.PublishAsync("cep.created", new
    {
        cep.Id,
        cep.Codigo,
        cep.Logradouro,
        cep.Cidade,
        cep.Uf,
        Action = "created",
        Timestamp = DateTime.UtcNow
    });

    return Results.Created($"/cep/{cep.Id}", cep);
});

// ========== READ (listar todos) ==========
app.MapGet("/cep", async (ApplicationDbContext db) =>
    await db.Cep.AsNoTracking().ToListAsync());

// ========== READ (por ID) ==========
app.MapGet("/cep/{id:int}", async (int id, ApplicationDbContext db) =>
    await db.Cep.FindAsync(id) is Cep cep
        ? Results.Ok(cep)
        : Results.NotFound());

// ========== UPDATE ==========
app.MapPut("/ceps/{id:int}", async (int id, Cep input, ApplicationDbContext db, RabbitMqPublisher publisher) =>
{
    var cep = await db.Cep.FindAsync(id);
    if (cep is null) return Results.NotFound();

    cep.Codigo = input.Codigo;
    cep.Logradouro = input.Logradouro;
    cep.Complemento = input.Complemento;
    cep.Bairro = input.Bairro;
    cep.Cidade = input.Cidade;
    cep.Uf = input.Uf;

    await db.SaveChangesAsync();

    await publisher.PublishAsync("cep.updated", new
    {
        cep.Id,
        cep.Codigo,
        cep.Logradouro,
        Action = "updated",
        Timestamp = DateTime.UtcNow
    });

    return Results.Ok(cep);
});

// ========== DELETE ==========
app.MapDelete("/cep/{id:int}", async (int id, ApplicationDbContext db, RabbitMqPublisher publisher) =>
{
    var cep = await db.Cep.FindAsync(id);
    if (cep is null) return Results.NotFound();

    db.Cep.Remove(cep);
    await db.SaveChangesAsync();

    await publisher.PublishAsync("cep.deleted", new
    {
        cep.Id,
        cep.Codigo,
        Action = "deleted",
        Timestamp = DateTime.UtcNow
    });

    return Results.NoContent();
});

app.Run();

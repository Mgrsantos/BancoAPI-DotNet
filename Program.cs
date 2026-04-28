using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Banco de dados
builder.Services.AddDbContext<BancoContext>(options =>
    options.UseSqlite("Data Source=banco.db"));

var app = builder.Build();

// Cria o banco automaticamente ao iniciar
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BancoContext>();
    db.Database.EnsureCreated();
}

// Swagger UI
app.UseSwagger();
app.UseSwaggerUI();

// ================================
// ENDPOINTS
// ================================

// Criar conta
app.MapPost("/contas", async (BancoContext db, CriarContaRequest request) =>
{
    var conta = new Conta { Titular = request.Titular, Saldo = 0 };
    db.Contas.Add(conta);
    await db.SaveChangesAsync();
    return Results.Created($"/contas/{conta.Id}", conta);
});

// Consultar conta
app.MapGet("/contas/{id}", async (BancoContext db, int id) =>
{
    var conta = await db.Contas.FindAsync(id);
    return conta is null ? Results.NotFound("Conta não encontrada.") : Results.Ok(conta);
});

// Depositar
app.MapPost("/contas/{id}/deposito", async (BancoContext db, int id, MovimentacaoRequest request) =>
{
    var conta = await db.Contas.FindAsync(id);
    if (conta is null) return Results.NotFound("Conta não encontrada.");
    if (request.Valor <= 0) return Results.BadRequest("Valor deve ser maior que zero.");
    conta.Saldo += request.Valor;
    await db.SaveChangesAsync();
    return Results.Ok(conta);
});

// Sacar
app.MapPost("/contas/{id}/saque", async (BancoContext db, int id, MovimentacaoRequest request) =>
{
    var conta = await db.Contas.FindAsync(id);
    if (conta is null) return Results.NotFound("Conta não encontrada.");
    if (request.Valor <= 0) return Results.BadRequest("Valor deve ser maior que zero.");
    if (conta.Saldo < request.Valor) return Results.BadRequest("Saldo insuficiente.");
    conta.Saldo -= request.Valor;
    await db.SaveChangesAsync();
    return Results.Ok(conta);
});

// Transferir
app.MapPost("/transferencias", async (BancoContext db, TransferenciaRequest request) =>
{
    var origem = await db.Contas.FindAsync(request.ContaOrigemId);
    var destino = await db.Contas.FindAsync(request.ContaDestinoId);
    if (origem is null || destino is null) return Results.NotFound("Conta não encontrada.");
    if (origem.Saldo < request.Valor) return Results.BadRequest("Saldo insuficiente.");
    origem.Saldo -= request.Valor;
    destino.Saldo += request.Valor;
    await db.SaveChangesAsync();
    return Results.Ok(new { Mensagem = "Transferência realizada com sucesso!", Origem = origem, Destino = destino });
});

app.Run();

// ================================
// MODELO
// ================================
class Conta
{
    public int Id { get; set; }
    public string Titular { get; set; } = string.Empty;
    public decimal Saldo { get; set; }
}

// ================================
// CONTEXTO DO BANCO DE DADOS
// ================================
class BancoContext : DbContext
{
    public BancoContext(DbContextOptions<BancoContext> options) : base(options) { }
    public DbSet<Conta> Contas => Set<Conta>();
}

// ================================
// REQUESTS
// ================================
record CriarContaRequest(string Titular);
record MovimentacaoRequest(decimal Valor);
record TransferenciaRequest(int ContaOrigemId, int ContaDestinoId, decimal Valor);
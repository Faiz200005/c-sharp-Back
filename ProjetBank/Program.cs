using Microsoft.EntityFrameworkCore;
using ProjetBank.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Connexion à la base de données
builder.Services.AddDbContext<BankDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Configuration des contrôleurs AVEC la correction pour les boucles JSON
// J'ai supprimé la ligne builder.Services.AddControllers() qui était en trop après
builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
        options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
    );

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Optionnel : si tu as des erreurs SSL à l'école, tu peux commenter cette ligne
// app.UseHttpsRedirection(); 

app.UseAuthorization();

app.MapControllers();

app.Run();
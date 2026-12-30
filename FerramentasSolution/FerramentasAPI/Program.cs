using FerramentasAPI.Repositories;
using FerramentasAPI.Endpoints; // Importa os endpoints da aplicação
using FerramentasDomain.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Injeta a implementação em memória do repositório
builder.Services.AddSingleton<IFerramentaRepository, FerramentaRepositoryInMemory>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Mapeia os endpoints reais da aplicação
app.MapFerramentaEndpoints();

app.Run();

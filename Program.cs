using SimulacaoIoT.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "SimulacaoIOT API", 
        Version = "v1" 
    });
});

builder.Services.AddSingleton<SimulacaoService>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); 

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SimulacaoIOT API V1");
    });
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
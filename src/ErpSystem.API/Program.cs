using ErpSystem.Application;
using ErpSystem.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();   // /openapi/v1.json
}

app.UseHttpsRedirection();

app.MapControllers();
app.MapHealthChecks("/health");   // answers "Healthy" when the API is running

app.Run();

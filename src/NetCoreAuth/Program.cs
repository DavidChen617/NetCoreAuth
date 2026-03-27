using CoreMesh.Dispatching.Extensions;
using CoreMesh.Endpoints.Extensions;
using CoreMesh.Result.Extensions;
using CoreMesh.Validation.Extensions;
using NetCoreAuth.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services
    .AddDispatching([typeof(Program).Assembly])
    .AddValidatable()
    .AddEndpoints([typeof(Program).Assembly])
    .AddCoreMeshExceptionHandling();

builder.Services.AddInfrastructureService(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapEndpoints();
app.UseCoreMeshExceptionHandling();

app.UseAuthentication();
app.UseHttpsRedirection();
app.UseAuthorization();

app.Run();

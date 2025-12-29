using CleanArch.Template.CompositionRoot;
using Scalar.AspNetCore;
using CleanArch.Template.CompositionRoot.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCompositionRoot(builder.Configuration);

var app = builder.Build();
app.UseApiDocumentation();

app.MapControllers();
app.MapHealthChecks("/health");
app.MapScalarApiReference();

app.Run();

public partial class Program;

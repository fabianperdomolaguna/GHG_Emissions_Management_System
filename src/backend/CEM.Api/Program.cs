using CEM.Api.Configuration;
using CEM.Api.Endpoints;
using CEM.Api.ErrorHandling;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApiDocumentation();
builder.Services.AddApiExceptionHandling();
builder.Services.AddDatabase(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

app.MapApiDocumentation();

app.MapCompaniesEndpoints();

app.Run();

public partial class Program;

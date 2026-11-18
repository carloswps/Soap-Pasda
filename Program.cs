using Soap_pasda.Extensions;
using Soap_pasda.Parsers;
using Soap_pasda.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSoapIntegration(builder.Configuration);

builder.Services.AddTransient<FeriadoService>();

builder.Services.AddTransient<SoapResponseParser>();
builder.Services.AddTransient<FeriadoParser>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) app.MapOpenApi();

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
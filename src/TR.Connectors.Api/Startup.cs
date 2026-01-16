using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TR.Connectors.Api.Auth;
using TR.Connectors.Api.Contexts;
using TR.Connectors.Api.Data;
using TR.Connectors.Api.Entities;

DataHelper.DeleteDB();

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory,
    $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"));
});

builder.Services.AddAuthorization();
builder.Services.AddBearerAuthentication(builder.Configuration);

builder.Services.AddTransient<UserContext>();

var app = builder.Build();

using var db = new UserContext();
db.Database.Migrate();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
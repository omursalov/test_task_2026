using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using TR.Connectors.Api.Auth;
using TR.Connectors.Api.Contexts;
using TR.Connectors.Api.Data;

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

builder.Services.AddDbContexts();

var app = builder.Build();

DatabaseHelper.Migrate();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

/*app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Users}/{id?}");*/

app.MapControllers();

app.Run();
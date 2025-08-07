using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StoreApp.Application;
using StoreApp.SqlServer;
using StoreApp.Web.Data;
using StoreApp.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSqlServer(builder.Configuration);
builder.Services.AddApplication(builder.Configuration);

// Add Identity and JWT services
builder.Services.AddIdentityServices(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddSwaggerWithAuth();

var app = builder.Build();

// Seed data
await DataSeeder.SeedDataAsync(app.Services);

app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI();

// Add authentication and authorization middleware
app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();
app.MapControllers();

app.Run();

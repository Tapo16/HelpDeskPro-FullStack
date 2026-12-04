using HelpDeskPro.Core.Entities;
using HelpDeskPro.Core.Interfaces;
using HelpDeskPro.Infrastructure.Repositories;
using HelpDeskPro.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using HelpDeskPro.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<ApplicationDbContext>(
options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
);

//user repository
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Service Dependency Injection
builder.Services.AddScoped<IUserService, UserService>();

//password hasher
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
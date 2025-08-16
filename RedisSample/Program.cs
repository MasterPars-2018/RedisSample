using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using RedisSample;
using RedisSample.Models;
using RedisSample.Routes;
using RedisSample.ViewModels;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure Postgresql.

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    string connectionString = builder.Configuration.GetConnectionString("Postgres")!;
    options.UseNpgsql(connectionString);
});

// Configure Redis.
builder.Services.AddStackExchangeRedisCache(options =>
{
    string redisConnection = builder.Configuration.GetConnectionString("Redis")!;
    options.Configuration = redisConnection;

});



var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


app.AddUserRoutes();

app.ApplyMigrations();

app.Run();


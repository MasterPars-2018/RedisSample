using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using RedisSample.Models;
using RedisSample.ViewModels;
using System.Text.Json;

namespace RedisSample.Routes;

public static class UserRoutes
{

    public static WebApplication AddUserRoutes(this WebApplication app)
    {

        app.MapPost("/users", async ([FromBody] CreateUserViewModel userViewModel, ApplicationDbContext dbContext) =>
        {

            var user = new User
            {
                Name = userViewModel.Name,
                Family = userViewModel.Family,
                Email = userViewModel.Email
            };

            await dbContext.Users.AddAsync(user);
            await dbContext.SaveChangesAsync();

            return Results.Ok(user.Id);

        }).WithTags("CreateUser");



        app.MapGet("/users", async ( ApplicationDbContext dbContext) =>
        {
 
            var  users  =  dbContext.Users.ToList();

            return Results.Ok(users);

        }).WithTags("CreateAllUsers");


        app.MapGet("/users/{userId:guid}", async (Guid userId,
            IDistributedCache distributedCache,
            ApplicationDbContext dbContext,
            CancellationToken cancellationToken
            ) =>
        {
            var key = $"users:{userId}";
            var jsonUser = await distributedCache.GetStringAsync(key);

            User? user = null;

            if (string.IsNullOrEmpty(jsonUser))
            {
                user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == userId, cancellationToken);

                if (user is null)
                {
                    return Results.NotFound("User Not Found");
                }
                await distributedCache.SetStringAsync(key, JsonSerializer.Serialize(user), cancellationToken);

                return Results.Ok(user);
            }

           user =  JsonSerializer.Deserialize<User>(jsonUser);
            return Results.Ok(user);
        })
        .WithName("GetUserById");


        return app;
    }

}

using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        // A scope is created to get an instance of the GameStoreContext from the DI container.
        //  This is necessary because the Migrate method needs to be called on an instance of the context, 
        // and we want to ensure that we are using the same instance that is configured 
        // in the DI container.
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GameStoreContext>();
        dbContext.Database.Migrate();
    }

    public static void AddGameStoreDB(this WebApplicationBuilder builder)
    {
        var connString = "Data Source=GameStore.db";
builder.Services.AddSqlite<GameStoreContext>(
    connString,
    optionsAction: options => options.UseSeeding((context, _) => {
        if (!context.Set<Genre>().Any()) {
            context.Set<Genre>().AddRange(
                new Genre { Name = "Fighting" },
                new Genre { Name = "Shooter" },
                new Genre { Name = "RPG" },
                new Genre { Name = "Platformer" },
                new Genre { Name = "Racing" }
            );
        };
        context.SaveChanges();
    })
);
    }
}

// First we got the access to our service scope, this is going to give us access to retrieve
// or to create an instance of our game store context directly here in the migrateDb method.
using GameStore.api.Models;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.Data;

public class GameStoreContext(DbContextOptions<GameStoreContext> options )
    : DbContext(options)
{
    public DbSet<Game> games => Set<Game>();
    public DbSet<Genre> genres => Set<Genre>();
}
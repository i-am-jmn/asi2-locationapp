using LocationApp.ApiService.Domain;
using Microsoft.EntityFrameworkCore;

namespace LocationApp.ApiService.Data;

public class RentalDbContext(DbContextOptions options) :
    DbContext(options)
{
    public DbSet<Loueur> Loueurs => Set<Loueur>();
    public DbSet<Voiture> Voitures => Set<Voiture>();
    public DbSet<Location> Locations => Set<Location>();
}
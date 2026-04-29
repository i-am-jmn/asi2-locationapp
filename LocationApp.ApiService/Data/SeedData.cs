namespace LocationApp.ApiService.Data;

using Microsoft.EntityFrameworkCore;
using Domain;

public static class SeedData
{
    public static async Task Initialize(RentalDbContext context)
    {
        if (!await context.Loueurs.AnyAsync())
        {
            var loueur1 = new Loueur 
            { 
                Nom = "Dupont", 
                Prenom = "Jean", 
                Mobile = "0601020304", 
                Ville = "Lyon",
                Pays = "France"
            };

            context.Loueurs.Add(loueur1);
            await context.SaveChangesAsync();
        }

        if (!await context.Voitures.AnyAsync())
        {
            context.Voitures.AddRange(
                new Voiture 
                { 
                    Immatriculation = "AA-123-BB", 
                    Marque = "Peugeot", 
                    Modele = "208", 
                    Categorie = "Citadine", 
                    PrixLocationParJour = 45.50m 
                },
                new Voiture 
                { 
                    Immatriculation = "CC-456-DD", 
                    Marque = "Tesla", 
                    Modele = "Model 3", 
                    Categorie = "Berline", 
                    PrixLocationParJour = 120.00m 
                }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Locations.AnyAsync())
        {
            var voiture = await context.Voitures.FirstAsync();
            var loueur = await context.Loueurs.FirstAsync();

            context.Locations.Add(new Location
            {
                VoitureId = voiture.Id,
                LoueurId = loueur.Id,
                DateDebut = DateTime.UtcNow,
                DateFin = DateTime.UtcNow.AddDays(3)
            });
            await context.SaveChangesAsync();
        }
    }
}
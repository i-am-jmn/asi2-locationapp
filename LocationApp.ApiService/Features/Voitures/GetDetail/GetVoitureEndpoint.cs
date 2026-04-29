using LocationApp.ApiService.Data;
using Microsoft.EntityFrameworkCore;

namespace LocationApp.ApiService.Features.Voitures.GetDetail;

public static class GetVoitureEndpoint
{
    public static void MapGetVoiture(this IEndpointRouteBuilder app)
    {
        app.MapGet("/voitures/{id}", async (int id, RentalDbContext db) =>
        {
            var targetDate = DateTime.UtcNow;
            
            var voiture = await db.Voitures
                .Where(v => v.Id == id)
                .Select(v => new VoitureDto(
                    v.Immatriculation,
                    v.Marque,
                    v.Modele,
                    v.Categorie,
                    v.PrixLocationParJour,
                    !db.Locations.Any(l =>
                        l.VoitureId == v.Id &&
                        targetDate >= l.DateDebut &&
                        targetDate <= l.DateFin &&
                        l.Annuler == false)
                ))
                .SingleOrDefaultAsync();

            if (voiture == null)
            {
                return Results.NotFound();
            }
            
            return Results.Ok(voiture);
        }).WithName("GetVoiture");
    }
}
using LocationApp.ApiService.Data;
using Microsoft.EntityFrameworkCore;

namespace LocationApp.ApiService.Features.Voitures.GetCatalogue;

public static class ListVoituresEndpoint
{
    public static void MapListVoitures(this IEndpointRouteBuilder app)
    {
        app.MapGet("/voitures", async (RentalDbContext db, string? categorie, string? immatriculation, DateTime? date) =>
        {
            var query = db.Voitures.AsQueryable();

            var targetDate = (date ?? DateTime.Now).ToUniversalTime();

            if (!String.IsNullOrEmpty(categorie))
            {
                query = query.Where(v => v.Categorie == categorie);
            }

            if (!String.IsNullOrEmpty(immatriculation))
            {
                query = query.Where(v => v.Immatriculation == immatriculation);
            }

            var voitures = await query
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
                .ToListAsync();

            return Results.Ok(voitures);
        }).WithName("GetVoitures");
    }
}
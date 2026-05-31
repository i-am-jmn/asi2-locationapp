using LocationApp.ApiService.Data;
using Microsoft.EntityFrameworkCore;

namespace LocationApp.ApiService.Features.Location.GetCatalogue;

public static class ListLocationsEndpoint
{
    public static void MapListLocations(this IEndpointRouteBuilder app)
    {
        app.MapGet("/locations", async (RentalDbContext db, String? immatriculation) =>
        {
            var query = db.Locations.AsQueryable();

            if (immatriculation != null)
            {
                query = query.Where(location => location.Voiture.Immatriculation.Equals(immatriculation));
            }
            
            var locations = await query.Select(location => new LocationDto(location.Voiture.Immatriculation,
                location.LoueurId, location.DateDebut, location.DateFin, location.Annuler, location.Paye)).ToListAsync();
            return Results.Ok(locations);
        }).WithName("GetLocations");
    }
}
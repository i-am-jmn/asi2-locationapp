using LocationApp.ApiService.Data;

namespace LocationApp.ApiService.Features.Location.Cancel;

public static class CancelLocationEndpoint
{
    public static void MapCancelLocation(this IEndpointRouteBuilder app)
    {
        app.MapDelete("/locations/{id}", async (int id, RentalDbContext db) =>
        {
            var location = await db.Locations.FindAsync(id);
            if (location == null)
            {
                return Results.NotFound();
            }

            location.Annuler = true;
            await db.SaveChangesAsync();
            return Results.NoContent();
        }).WithName("CancelLocation");
    }
}
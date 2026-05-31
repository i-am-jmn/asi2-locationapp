using FluentValidation;
using LocationApp.ApiService.Data;
using LocationApp.ApiService.Features.Location.Services;
using Microsoft.EntityFrameworkCore;

namespace LocationApp.ApiService.Features.Location.Reserver;

public static class ReserverEndpoint
{
    public static void MapReserver(this IEndpointRouteBuilder app)
    {
        app.MapPost("/locations", async (ReserverRequest request, IValidator<ReserverRequest> validator, RentalDbContext db, LocationService service, PaiementClient paiementClient) =>
        {
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return Results.ValidationProblem(validationResult.ToDictionary());
            }

            var voiture = await db.Voitures.SingleOrDefaultAsync(voiture => voiture.Immatriculation.Equals(request.Immatriculation));
            var loueur = db.Loueurs.SingleOrDefault(loueur => loueur.Id == request.LoueurId);

            if (voiture is null || loueur is null)
            {
                return Results.NotFound();
            }

            var prix = service.CalculerPrixTotal(voiture.PrixLocationParJour, request.DateDebut, request.DateFin);

            var paiement = await paiementClient.PayerAsync(request.NumeroCB, request.DateExpirationCB);

            var location = new Domain.Location
            {
                Voiture = voiture,
                Loueur = loueur,
                DateDebut = request.DateDebut.ToUniversalTime(),
                DateFin = request.DateFin.ToUniversalTime(),
                Paye = paiement.Succes
            };
            db.Locations.Add(location);
            await db.SaveChangesAsync();

            return Results.Ok(new ReserverResponse(
                location.Id,
                prix,
                paiement.Succes,
                paiement.Message));
        }).WithName("CreerLocation");
    }
}

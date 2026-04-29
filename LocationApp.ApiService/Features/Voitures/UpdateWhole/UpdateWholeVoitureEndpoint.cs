using FluentValidation;
using LocationApp.ApiService.Data;

namespace LocationApp.ApiService.Features.Voitures.UpdateWhole;

public static class UpdateWholeVoitureEndpoint
{
    public static void MapUpdateWholeVoiture(this IEndpointRouteBuilder app)
    {
        app.MapPut("/voitures/{id}", async (int id, UpdateWholeVoitureRequest request, IValidator<UpdateWholeVoitureRequest> validator, RentalDbContext db) =>
        {
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return Results.ValidationProblem(validationResult.ToDictionary());
            }
            
            var voiture = await db.Voitures.FindAsync(id);
            if (voiture is null) 
            {
                return Results.NotFound();
            }

            voiture.Marque = request.Marque;
            voiture.Modele = request.Modele;
            voiture.Immatriculation = request.Immatriculation;
            voiture.PrixLocationParJour = request.PrixParJour;
            voiture.Categorie = request.Categorie;

            await db.SaveChangesAsync();
            return Results.NoContent();
        }).WithName("UpdateWholeVoiture");
    }
}
using FluentValidation;
using LocationApp.ApiService.Data;

namespace LocationApp.ApiService.Features.Voitures.UpdatePartial;

public static class UpdatePartialVoitureEndpoint
{
    public static void MapUpdatePartialVoiture(this IEndpointRouteBuilder app)
    {
        app.MapPatch("/voitures/{id}", async (int id, UpdatePartialVoitureRequest request, IValidator<UpdatePartialVoitureRequest> validator, RentalDbContext db) =>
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

            if (request.Immatriculation is not null && request.Immatriculation != voiture.Immatriculation)
            {
                voiture.Immatriculation = request.Immatriculation;
            }
            
            if (request.Categorie is not null && request.Categorie != voiture.Categorie)
            {
                voiture.Categorie = request.Categorie;
            }
            
            if (request.Marque is not null && request.Marque != voiture.Marque)
            {
                voiture.Marque = request.Marque;
            }
            
            if (request.Modele is not null && request.Modele != voiture.Modele)
            {
                voiture.Modele = request.Modele;
            }
            
            if (request.PrixParJour is not null && request.PrixParJour != voiture.PrixLocationParJour)
            {
                voiture.PrixLocationParJour = request.PrixParJour.Value;
            }
            
            db.Voitures.Update(voiture);
            await db.SaveChangesAsync();
            return Results.NoContent();
        }).WithName("UpdatePartialVoiture");
    }
}
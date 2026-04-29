using FluentValidation;
using LocationApp.ApiService.Data;
using LocationApp.ApiService.Domain;

namespace LocationApp.ApiService.Features.Voitures.Create;

public static class CreateVoitureEndpoint
{
    public static void MapCreateVoiture(this IEndpointRouteBuilder app)
    {
        app.MapPost("/voitures", async (CreateVoitureRequest request, IValidator<CreateVoitureRequest> validator, RentalDbContext db) =>
        {
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return Results.ValidationProblem(validationResult.ToDictionary());
            }
            
            var voiture = new Voiture
            {
                Immatriculation = request.Immatriculation,
                Categorie = request.Categorie,
                Marque = request.Marque,
                Modele = request.Modele,
                PrixLocationParJour = request.PrixParJour
            };
            db.Voitures.Add(voiture);
            await db.SaveChangesAsync();
            return Results.Ok(new VoitureDto(voiture.Immatriculation, voiture.Marque, voiture.Modele, voiture.Categorie, voiture.PrixLocationParJour, true));
        });
    }
}
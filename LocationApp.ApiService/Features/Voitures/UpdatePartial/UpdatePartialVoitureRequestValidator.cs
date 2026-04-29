using FluentValidation;

namespace LocationApp.ApiService.Features.Voitures.UpdatePartial;

public class UpdatePartialVoitureRequestValidator : AbstractValidator<UpdatePartialVoitureRequest>
{
    public UpdatePartialVoitureRequestValidator()
    {
        RuleFor(v => v.Immatriculation)
            .NotEmpty().WithMessage("L'immatriculation est obligatoire.")
            .Matches(@"^[A-Z]{2}-\d{3}-[A-Z]{2}$")
            .WithMessage("Le format doit être AA-123-BB.");

        RuleFor(v => v.Marque)
            .NotEmpty().WithMessage("La marque est obligatoire.")
            .MaximumLength(50).WithMessage("La marque ne doit pas dépasser 50 caractères.");

        RuleFor(v => v.Modele)
            .NotEmpty().WithMessage("Le modèle est obligatoire.");

        RuleFor(v => v.Categorie)
            .NotEmpty().WithMessage("La catégorie (ex: Citadine, Berline) est obligatoire.");

        RuleFor(v => v.PrixParJour)
            .GreaterThan(0).WithMessage("Le prix par jour doit être strictement supérieur à 0.");
    }
}
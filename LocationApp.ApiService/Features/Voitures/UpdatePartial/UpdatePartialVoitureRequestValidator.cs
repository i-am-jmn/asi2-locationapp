using FluentValidation;

namespace LocationApp.ApiService.Features.Voitures.UpdatePartial;

public class UpdatePartialVoitureRequestValidator : AbstractValidator<UpdatePartialVoitureRequest>
{
    public UpdatePartialVoitureRequestValidator()
    {
        RuleFor(v => v.Immatriculation)
            .Matches(@"^[A-Z]{2}-\d{3}-[A-Z]{2}$")
            .WithMessage("Le format doit être AA-123-BB.")
            .When(v => v.Immatriculation != null);

        RuleFor(v => v.Marque)
            .MaximumLength(50).WithMessage("La marque ne doit pas dépasser 50 caractères.")
            .When(v => v.Marque != null);

        RuleFor(v => v.Modele)
            .NotEmpty().WithMessage("Le modèle ne peut pas être une chaîne vide s'il est fourni.")
            .When(v => v.Modele != null);

        RuleFor(v => v.Categorie)
            .NotEmpty().WithMessage("La catégorie ne peut pas être une chaîne vide s'il est fourni.")
            .When(v => v.Categorie != null);

        RuleFor(v => v.PrixParJour)
            .GreaterThan(0).WithMessage("Le prix par jour doit être strictement supérieur à 0.")
            .When(v => v.PrixParJour != null);
    }
}
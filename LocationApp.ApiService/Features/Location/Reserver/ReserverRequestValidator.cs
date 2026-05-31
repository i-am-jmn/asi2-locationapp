using FluentValidation;

namespace LocationApp.ApiService.Features.Location.Reserver;

public class ReserverRequestValidator : AbstractValidator<ReserverRequest>
{
    public ReserverRequestValidator()
    {
        RuleFor(x => x.Immatriculation)
            .NotEmpty().WithMessage("L'immatriculation est obligatoire.")
            .Matches(@"^[A-Z]{2}-\d{3}-[A-Z]{2}$")
            .WithMessage("Le format de l'immatriculation doit être AA-123-BB.");

        RuleFor(x => x.LoueurId)
            .NotEmpty().WithMessage("L'identifiant du loueur est obligatoire.")
            .GreaterThan(0).WithMessage("L'ID du loueur doit être valide.");

        RuleFor(x => x.DateDebut)
            .NotEmpty()
            .GreaterThanOrEqualTo(DateTime.Today)
            .WithMessage("La date de début ne peut pas être dans le passé.");

        RuleFor(x => x.DateFin)
            .NotEmpty()
            .GreaterThanOrEqualTo(x => x.DateDebut)
            .WithMessage("La date de fin doit être égale ou postérieure à la date de début.");

        RuleFor(x => x.NumeroCB)
            .NotEmpty().WithMessage("Le numéro de CB est obligatoire.");

        RuleFor(x => x.DateExpirationCB)
            .NotEmpty().WithMessage("La date d'expiration de la CB est obligatoire.");
    }
}
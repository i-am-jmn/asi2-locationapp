namespace LocationApp.ApiService.Features.Voitures.UpdatePartial;

public record UpdatePartialVoitureRequest(
    string? Immatriculation,
    string? Marque,
    string? Modele,
    string? Categorie,
    decimal? PrixParJour);
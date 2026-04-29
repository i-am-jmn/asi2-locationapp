namespace LocationApp.ApiService.Features.Voitures.UpdateWhole;

public record UpdateWholeVoitureRequest(
    string Immatriculation,
    string Marque,
    string Modele,
    string Categorie,
    decimal PrixParJour);
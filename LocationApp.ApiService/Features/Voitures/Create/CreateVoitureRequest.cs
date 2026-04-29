namespace LocationApp.ApiService.Features.Voitures.Create;

public record CreateVoitureRequest(
    string Immatriculation,
    string Marque,
    string Modele,
    string Categorie,
    decimal PrixParJour);
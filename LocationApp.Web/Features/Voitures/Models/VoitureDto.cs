namespace LocationApp.Web.Features.Voitures.Models;

public record VoitureDto(
    string Immatriculation,
    string Marque,
    string Modele,
    string Categorie,
    decimal PrixParJour,
    bool EstDisponible);

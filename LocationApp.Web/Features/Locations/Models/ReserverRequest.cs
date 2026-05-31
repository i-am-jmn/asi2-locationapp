namespace LocationApp.Web.Features.Locations.Models;

public record ReserverRequest(
    string Immatriculation,
    int LoueurId,
    DateTime DateDebut,
    DateTime DateFin,
    string NumeroCB,
    DateOnly DateExpirationCB);

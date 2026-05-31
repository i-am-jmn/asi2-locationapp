namespace LocationApp.ApiService.Features.Location.Reserver;

public record ReserverRequest(
    string Immatriculation,
    int LoueurId,
    DateTime DateDebut,
    DateTime DateFin,
    string NumeroCB,
    DateOnly DateExpirationCB);
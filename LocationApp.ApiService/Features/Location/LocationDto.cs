namespace LocationApp.ApiService.Features.Location;

public record LocationDto(
    String Immatriculation,
    int LoueurId,
    DateTime DateDebut,
    DateTime DateFin,
    bool Annuler,
    bool Paye);
namespace LocationApp.Web.Features.Locations.Models;

public record LocationDto(
    string Immatriculation,
    int LoueurId,
    DateTime DateDebut,
    DateTime DateFin,
    bool Annuler,
    bool Paye);

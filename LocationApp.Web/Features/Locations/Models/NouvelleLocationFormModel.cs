using System.ComponentModel.DataAnnotations;

namespace LocationApp.Web.Features.Locations.Models;

public class NouvelleLocationFormModel
{
    [Required(ErrorMessage = "L'immatriculation est obligatoire.")]
    [RegularExpression(@"^[A-Z]{2}-\d{3}-[A-Z]{2}$", ErrorMessage = "Format attendu : AA-123-BB")]
    public string Immatriculation { get; set; } = "";

    [Required(ErrorMessage = "L'ID loueur est obligatoire.")]
    [Range(1, int.MaxValue, ErrorMessage = "L'ID loueur doit être positif.")]
    public int LoueurId { get; set; } = 1;

    [Required(ErrorMessage = "La date de début est obligatoire.")]
    public DateTime DateDebut { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "La date de fin est obligatoire.")]
    public DateTime DateFin { get; set; } = DateTime.Today.AddDays(1);

    [Required(ErrorMessage = "Le numéro de CB est obligatoire.")]
    public string NumeroCB { get; set; } = "";

    [Required]
    [Range(1, 12, ErrorMessage = "Le mois doit être entre 1 et 12.")]
    public int MoisExpiration { get; set; } = DateTime.Today.Month;

    [Required]
    [Range(2024, 2050, ErrorMessage = "L'année est invalide.")]
    public int AnneeExpiration { get; set; } = DateTime.Today.Year;
}

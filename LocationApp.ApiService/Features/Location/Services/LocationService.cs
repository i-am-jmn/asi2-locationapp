namespace LocationApp.ApiService.Features.Location.Services;

public class LocationService
{
    public decimal CalculerPrixTotal(decimal prixJour, DateTime debut, DateTime fin)
    {
        var span = (int) (fin - debut).TotalDays + 1;
        if (span <= 0)
        {
            throw new ArgumentException("La fin doit être postérieure au début");
        }

        return prixJour * span;
    }
}
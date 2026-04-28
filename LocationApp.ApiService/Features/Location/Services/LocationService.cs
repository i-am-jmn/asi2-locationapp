namespace LocationApp.ApiService.Features.Location;

public class LocationService
{
    public decimal CalculerPrixTotal(decimal prixJour, DateTime debut, DateTime fin)
    {
        var span = fin - debut;
        if (span.TotalDays < 0)
        {
            return 0;
        }

        return prixJour * (decimal) span.TotalDays;
    }
}
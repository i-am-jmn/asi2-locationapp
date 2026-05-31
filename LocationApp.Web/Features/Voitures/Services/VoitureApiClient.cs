using LocationApp.Web.Features.Voitures.Models;

namespace LocationApp.Web.Features.Voitures.Services;

public class VoitureApiClient(HttpClient http)
{
    public async Task<List<VoitureDto>> GetCatalogueAsync(DateTime? date = null)
    {
        var url = date.HasValue
            ? $"/voitures?date={date.Value:yyyy-MM-ddTHH:mm:ss}"
            : "/voitures";
        return await http.GetFromJsonAsync<List<VoitureDto>>(url) ?? [];
    }
}

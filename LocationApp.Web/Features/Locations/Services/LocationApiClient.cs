using LocationApp.Web.Features.Locations.Models;

namespace LocationApp.Web.Features.Locations.Services;

public class LocationApiClient(HttpClient http)
{
    public async Task<List<LocationDto>> GetLocationsAsync(string? immatriculation = null)
    {
        var url = immatriculation != null
            ? $"/locations?immatriculation={Uri.EscapeDataString(immatriculation)}"
            : "/locations";
        return await http.GetFromJsonAsync<List<LocationDto>>(url) ?? [];
    }

    public async Task<ReserverResponse?> CreerLocationAsync(ReserverRequest request)
    {
        var response = await http.PostAsJsonAsync("/locations", request);
        if (!response.IsSuccessStatusCode)
        {
            var corps = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Erreur {(int)response.StatusCode} : {corps}");
        }
        return await response.Content.ReadFromJsonAsync<ReserverResponse>();
    }
}

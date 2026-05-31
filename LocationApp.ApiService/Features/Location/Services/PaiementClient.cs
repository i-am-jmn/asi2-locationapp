namespace LocationApp.ApiService.Features.Location.Services;

public class PaiementClient(HttpClient httpClient)
{
    public async Task<PaiementResultat> PayerAsync(string numeroCB, DateOnly dateExpiration)
    {
        var response = await httpClient.PostAsJsonAsync("/paiement", new
        {
            NumeroCB = numeroCB,
            DateExpiration = dateExpiration
        });

        return await response.Content.ReadFromJsonAsync<PaiementResultat>()
               ?? new PaiementResultat(false, "Réponse invalide du service de paiement");
    }
}

public record PaiementResultat(bool Succes, string Message);

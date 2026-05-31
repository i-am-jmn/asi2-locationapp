namespace LocationApp.ApiService.Features.Location.Reserver;

public record ReserverResponse(int Id, decimal PrixTotal, bool Paye, String Message);
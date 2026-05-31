var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapDefaultEndpoints();

app.MapPost("/paiement", (PaiementRequest request) =>
{
    if (!EstLuhnValide(request.NumeroCB))
        return Results.Ok(new PaiementResponse(false, "Numéro de CB invalide (algorithme de Luhn)"));

    if (request.DateExpiration < DateOnly.FromDateTime(DateTime.Today))
        return Results.Ok(new PaiementResponse(false, "Carte bancaire expirée"));

    return Results.Ok(new PaiementResponse(true, "Paiement accepté"));
}).WithName("Payer");

app.Run();

static bool EstLuhnValide(string numero)
{
    numero = numero.Replace(" ", "").Replace("-", "");
    if (numero.Length == 0 || numero.Any(c => !char.IsDigit(c)))
        return false;

    int somme = 0;
    bool doubler = false;
    for (int i = numero.Length - 1; i >= 0; i--)
    {
        int chiffre = numero[i] - '0';
        if (doubler)
        {
            chiffre *= 2;
            if (chiffre > 9) chiffre -= 9;
        }
        somme += chiffre;
        doubler = !doubler;
    }
    return somme % 10 == 0;
}

record PaiementRequest(string NumeroCB, DateOnly DateExpiration);
record PaiementResponse(bool Succes, string Message);

using FluentAssertions;
using LocationApp.ApiService.Features.Location.Reserver;
using LocationApp.ApiService.Features.Location.Services;
using NUnit.Framework;

namespace LocationApp.Tests.Features.Location;

[TestFixture]
public class LocationServiceTests
{
    private LocationService _locationService;

    [SetUp]
    public void Setup()
    {
        _locationService = new LocationService();
    }

    [Test]
    public void CalculerPrixTotal_DoitRetourner360_Pour120ParJourSur3Jours()
    {
        decimal prixParJour = 120;
        var debut = new DateTime(2024, 1, 1);
        var fin = new DateTime(2024, 1, 3);

        var resultat = _locationService.CalculerPrixTotal(prixParJour, debut, fin);

        resultat.Should().Be(360);
    }

    [Test]
    public void CalculerPrixTotal_DoitFacturerUnJour_SiDatesIdentiques()
    {
        var debut = new DateTime(2024, 1, 1);
        var fin = new DateTime(2024, 1, 1);

        var resultat = _locationService.CalculerPrixTotal(100, debut, fin);
        resultat.Should().Be(100);
    }

    [Test]
    public void CalculerPrixTotal_DoitGererLeChangementDannee()
    {
        decimal prixParJour = 100;
        var debut = new DateTime(2023, 12, 30);
        var fin = new DateTime(2024, 1, 2);

        var resultat = _locationService.CalculerPrixTotal(prixParJour, debut, fin);

        resultat.Should().Be(400);
    }

    [Test]
    public void CalculerPrixTotal_DoitLeverException_SiDateFinAvantDateDebut()
    {
        var debut = new DateTime(2024, 2, 1);
        var fin = new DateTime(2024, 1, 1);

        Action act = () => _locationService.CalculerPrixTotal(100, debut, fin);

        act.Should().Throw<ArgumentException>();
    }
    
    [Test]
    public void Validation_Immatriculation_DoitEtreAuBonFormat()
    {
        var request = new ReserverRequest("MauvaisFormat", 1, DateTime.Now, DateTime.Now.AddDays(1), "4532015112830366", new DateOnly(2027, 12, 1));
        var validator = new ReserverRequestValidator();

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Immatriculation");
    }
}
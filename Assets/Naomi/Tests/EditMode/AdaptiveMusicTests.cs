using NUnit.Framework;
using UnityEngine;

public class AdaptiveMusicTests
{
    private GameObject objet;
    private AdaptiveMusic musique;

    [SetUp]
    public void Preparer()
    {
        objet = new GameObject("AdaptiveMusic");
        musique = objet.AddComponent<AdaptiveMusic>();
    }

    [TearDown]
    public void Nettoyer()
    {
        Object.DestroyImmediate(objet);
    }

    [Test]
    public void CalculerIntensite_EnnemiTresProche_RetourneUn()
    {
        // Arrange
        float distance = 1f;

        // Act
        float intensite = musique.CalculerIntensite(distance);

        // Assert
        Assert.AreEqual(1f, intensite, 0.001f, "Un ennemi tres proche doit donner l'intensite maximale.");
    }

    [Test]
    public void CalculerIntensite_EnnemiLoin_RetourneZero()
    {
        // Arrange
        float distance = 50f;

        // Act
        float intensite = musique.CalculerIntensite(distance);

        // Assert
        Assert.AreEqual(0f, intensite, 0.001f, "Un ennemi tres loin doit donner une intensite nulle.");
    }

    [Test]
    public void CalculerIntensite_DistanceMilieu_RetourneUneValeurIntermediaire()
    {
        // Arrange
        float distance = (musique.distanceMin + musique.distanceMax) / 2f;

        // Act
        float intensite = musique.CalculerIntensite(distance);

        // Assert
        Assert.AreEqual(0.5f, intensite, 0.01f, "Au milieu de la zone, l'intensite doit etre environ 0.5.");
    }
}

using NUnit.Framework;
using UnityEngine;

public class GrannyVisionTests
{
    private const float Distance = 10f;
    private const float Angle = 90f;

    private static readonly Vector3 Origine = Vector3.zero;
    private static readonly Vector3 Avant = Vector3.forward;

    [Test]
    public void ChampDeVision_CibleDevantDansLaDistance_EstVue()
    {
        Vector3 cible = new Vector3(0f, 0f, 5f);

        Assert.IsTrue(GrannyVision.EstDansChampDeVision(Origine, Avant, cible, Distance, Angle));
    }

    [Test]
    public void ChampDeVision_CibleDerriere_NestPasVue()
    {
        Vector3 cible = new Vector3(0f, 0f, -5f);

        Assert.IsFalse(GrannyVision.EstDansChampDeVision(Origine, Avant, cible, Distance, Angle));
    }

    [Test]
    public void ChampDeVision_CibleTropLoin_NestPasVue()
    {
        Vector3 cible = new Vector3(0f, 0f, Distance + 0.1f);

        Assert.IsFalse(GrannyVision.EstDansChampDeVision(Origine, Avant, cible, Distance, Angle));
    }

    [TestCase(44f, true)]
    [TestCase(-44f, true)]
    [TestCase(46f, false)]
    [TestCase(-46f, false)]
    public void ChampDeVision_RespecteLaLimiteDeLAngle(float angleCible, bool attendu)
    {
        Vector3 cible = Quaternion.Euler(0f, angleCible, 0f) * Vector3.forward * 5f;

        Assert.AreEqual(attendu, GrannyVision.EstDansChampDeVision(Origine, Avant, cible, Distance, Angle));
    }

    [Test]
    public void ChampDeVision_DifferenceDeHauteur_EstIgnoree()
    {
        Vector3 cible = new Vector3(0f, 50f, 5f);

        Assert.IsTrue(GrannyVision.EstDansChampDeVision(Origine, Avant, cible, Distance, Angle));
    }

    [Test]
    public void ChampDeVision_CibleSurLaGranny_EstVue()
    {
        Assert.IsTrue(GrannyVision.EstDansChampDeVision(Origine, Avant, Origine, Distance, Angle));
    }

    [Test]
    public void ChampDeVision_DirectionAvantVerticale_NeVoitRien()
    {
        Vector3 cible = new Vector3(0f, 0f, 5f);

        Assert.IsFalse(GrannyVision.EstDansChampDeVision(Origine, Vector3.up, cible, Distance, Angle));
    }


    [Test]
    public void Laisse_PositionDansLeRayon_EstAcceptee()
    {
        Assert.IsTrue(GrannyVision.EstDansLaisse(new Vector3(3f, 0f, 0f), Origine, 6f));
    }

    [Test]
    public void Laisse_PositionHorsDuRayon_EstRefusee()
    {
        Assert.IsFalse(GrannyVision.EstDansLaisse(new Vector3(6.1f, 0f, 0f), Origine, 6f));
    }

    [Test]
    public void Laisse_PositionExactementSurLeRayon_EstAcceptee()
    {
        Assert.IsTrue(GrannyVision.EstDansLaisse(new Vector3(0f, 0f, 6f), Origine, 6f));
    }

    [Test]
    public void Laisse_Hauteur_EstIgnoree()
    {
        Assert.IsTrue(GrannyVision.EstDansLaisse(new Vector3(1f, 100f, 1f), Origine, 6f));
    }
}

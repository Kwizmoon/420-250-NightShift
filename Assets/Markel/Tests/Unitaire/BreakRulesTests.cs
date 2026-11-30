using NUnit.Framework;
using System;

public class BreakRulesTests
{
    [Test]
    public void Bottle_HitHard_Breaks()
    {
       
        float impulse = 4f;
        float mass = 0.5f;
        float breakSpeed = 4f;

        
        // Act
        bool result = BreakRules.ShouldBreak(impulse, mass, breakSpeed);

        // Assert
        Assert.IsTrue(result);
    }

    [Test]
    public void Bottle_HitSoftly_DoesNotBreak()
    {
        
        bool result = BreakRulesTests.ShouldBreak(1f, 0.5f, 4f);

        Assert.IsFalse(result);
    }

    private static bool ShouldBreak(float v1, float v2, float v3)
    {
        throw new NotImplementedException();
    }

    [Test]
    public void HeavyTable_PushedByPlayer_DoesNotBreak()
    {
        // Table de 15 kg poussée par un joueur : 8 / 15 = environ 0,5 m/s
        bool result = BreakRules.ShouldBreak(8f, 15f, 4f);

        Assert.IsFalse(result);
    }
}

internal class BreakRules
{
    internal static bool ShouldBreak(float impulse, float mass, float breakSpeed)
    {
        throw new NotImplementedException();
    }
}
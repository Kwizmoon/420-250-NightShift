using NUnit.Framework;

// Teste la règle de l'indice d'attaque : affiché seulement si le marteau
// est équipé ET qu'on ne l'a jamais utilisé.
public class AttackHintStateTests {
    private AttackHintState hint;

    // Nouvel état avant chaque test.
    [SetUp]
    public void SetUp() => hint = new AttackHintState();

    // Sans marteau, pas d'indice.
    [Test]
    public void NoHammer_HintHidden() =>
        Assert.IsFalse(hint.ShouldShow(hammerEquipped: false));

    // Marteau équipé et jamais utilisé : l'indice s'affiche.
    [Test]
    public void HammerEquipped_NeverAttacked_HintShown() =>
        Assert.IsTrue(hint.ShouldShow(hammerEquipped: true));

    // Après la 1re attaque, l'indice disparaît même si le marteau reste équipé.
    [Test]
    public void AfterFirstAttack_HintHiddenEvenIfHammerEquipped()
    {
        hint.RegisterHammerAttack();

        Assert.IsFalse(hint.ShouldShow(hammerEquipped: true));
    }

    // L'indice ne revient pas si on range puis rééquipe le marteau.
    [Test]
    public void HintStaysHidden_AfterUnequipAndReequip()
    {
        hint.RegisterHammerAttack();

        Assert.IsFalse(hint.ShouldShow(hammerEquipped: true));
    }

    // L'attaque met bien le drapeau à true.
    [Test]
    public void RegisterHammerAttack_SetsFlag()
    {
        hint.RegisterHammerAttack();

        Assert.IsTrue(hint.HasAttackedWithHammer);
    }
}
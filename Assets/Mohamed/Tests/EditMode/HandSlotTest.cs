using NUnit.Framework;

// Teste la règle d'équipement d'une main : équiper, déséquiper, cas invalides.
public class HandSlotTests {
    private HandSlot<object> slot;
    private readonly object flashlight = new object(); // item factice (lampe)
    private readonly object hammer = new object();     // item factice (marteau)

    // Nouvelle main vide avant chaque test, pour que les tests restent indépendants.
    [SetUp]
    public void SetUp() => slot = new HandSlot<object>();

    // État initial : la main est vide.
    [Test]
    public void NewSlot_IsEmpty()
    {
        Assert.IsTrue(slot.IsEmpty);
        Assert.IsNull(slot.Current);
    }

    // Main vide + item valide => l'item est équipé.
    [Test]
    public void Toggle_OnEmptySlot_EquipsItem()
    {
        var result = slot.Toggle(flashlight);

        Assert.AreEqual(EquipResult.Equipped, result);
        Assert.AreSame(flashlight, slot.Current);
    }

    // Main pleine => on déséquipe (même touche = on range).
    [Test]
    public void Toggle_OnOccupiedSlot_Unequips()
    {
        slot.Toggle(flashlight);

        var result = slot.Toggle(flashlight);

        Assert.AreEqual(EquipResult.Unequipped, result);
        Assert.IsTrue(slot.IsEmpty);
    }

    // Cas invalide : équiper null (ex. inventaire trop court) ne change rien.
    [Test]
    public void Toggle_WithNullItemOnEmptySlot_IsInvalid()
    {
        var result = slot.Toggle(null);

        Assert.AreEqual(EquipResult.Invalid, result);
        Assert.IsTrue(slot.IsEmpty);
    }

    // Main pleine : l'item passé est ignoré, on déséquipe seulement.
    [Test]
    public void Toggle_OnOccupiedSlot_IgnoresPassedItemAndUnequips()
    {
        slot.Toggle(flashlight);

        var result = slot.Toggle(hammer);

        Assert.AreEqual(EquipResult.Unequipped, result);
        Assert.IsNull(slot.Current);
    }

    // Après avoir rangé un item, on peut en équiper un autre.
    [Test]
    public void Toggle_AfterUnequip_CanEquipAnotherItem()
    {
        slot.Toggle(flashlight);
        slot.Toggle(flashlight);

        slot.Toggle(hammer);

        Assert.AreSame(hammer, slot.Current);
    }

    // Main gauche et main droite ne s'influencent pas.
    [Test]
    public void TwoSlots_AreIndependent()
    {
        var left = new HandSlot<object>();
        var right = new HandSlot<object>();

        left.Toggle(flashlight);

        Assert.IsFalse(left.IsEmpty);
        Assert.IsTrue(right.IsEmpty);
    }
}
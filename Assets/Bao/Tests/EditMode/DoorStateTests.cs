using NUnit.Framework;
using UnityEditor.VersionControl;

public class DoorStateTests
{
    [Test]
    public void TestIsOpenWhenDoorIsNew()
    {
        // Arrange
        var door = new DoorState();

        // Act
        bool isOpen = door.IsOpen;

        // Assert
        Assert.IsFalse(isOpen, "Une nouvelle porte doit être fermée");
    }

    [Test]
    public void TestToggleWhenDoorIsClosed()
    {
        // Arrange
        var door = new DoorState();

        // Act
        bool changed = door.Toggle();

        // Assert
        Assert.True(changed, "Toggle doit signaler un changement.");
        Assert.IsTrue(door.IsOpen, "La porte doit être ouverte.");
    }

    [Test]
    public void TestToggleWhenDoorIsOpen()
    {
        // Arrange
        // Ouvre la porte 1ere fois
        var door = new DoorState();
        door.Toggle();

        // Act + Assert
        door.Toggle();
        Assert.False(door.IsOpen, "La porte doit être refermée.");
    }

    [Test]
    public void TestToggleWhenDoorIsLocked()
    {
        // Arrange
        var door = new DoorState();
        door.Lock();

        // Act
        bool changed = door.Toggle();

        // Assert
        Assert.False(changed, "Une porte verrouillé ne change pas d'état.");
        Assert.IsFalse(door.IsOpen, "Une porte verrouillée reste fermé.");
    }

    [Test]
    public void TestLockWhenDoorIsClosed()
    {
        // Arrange
        var door = new DoorState();

        // Act
        bool locked = door.Lock();

        // Assert
        Assert.IsTrue(locked, "On peut verrouiller une porte fermée.");
        Assert.IsTrue(door.IsLocked, "La porte doit être verrouillée.");
    }

    [Test]
    public void TestLockWhenDoorIsOpen()
    {
        // Arrange
        var door = new DoorState();
        door.Toggle();

        // Act
        bool locked = door.Lock();

        // Assert
        Assert.IsFalse(locked, "On peut pas verrouiller une porte ouverte.");
        Assert.IsFalse(door.IsLocked, "La porte ne doit pas être verrouillée.");
    }

    [Test]
    public void TestUnlockWhenDoorIsLocked()
    {
        // Arrange
        var door = new DoorState();
        door.Lock();

        // Act
        door.Unlock();

        // Assert
        Assert.IsFalse(door.IsLocked, "La porte doit être déverrouillée");
        Assert.IsTrue(door.Toggle(), "La porte déverrouillée doit pouvoir s'ouvrir");
    }
}

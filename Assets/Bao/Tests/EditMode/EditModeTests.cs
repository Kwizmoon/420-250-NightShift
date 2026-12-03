
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;


public class EditModeTests
{
    private const string ScenePath = "Assets/Bao/Scene/Scene.unity";

    // Pour les DoorHandle dans la hiérarchie
    // Prend en paramètre un string qui va correspondre à string doorName
    [TestCase("DoorHandle")]
    [TestCase("DoorHandle (1)")]
    [TestCase("DoorHandle (2)")]
    [TestCase("DoorHandle (3)")]
    [TestCase("DoorHandle (4)")]

    [Test]
    public void TestDoorHandleConfig(string doorName)
    {

        // Arrange
        SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath); // vérifie que le fichier ded la scène existe
        Assert.IsNotNull(sceneAsset, $"Aucune scène trouvée à {ScenePath}");
        EditorSceneManager.OpenScene(ScenePath); // charger la scène

        GameObject door = GameObject.Find(doorName); 
        Assert.IsNotNull(door, $"{doorName} n'a pas été trouvé dans la scène.");

        // Act : Animation

        Animator animator = door.GetComponent<Animator>();

        // Assert : Animation
        Assert.IsNotNull(animator, $"{doorName} : Animator manquant");
        Assert.IsNotNull(animator.runtimeAnimatorController, $"{doorName} : controller d'animation manquant");


        // Act : Détection du joueur
        BoxCollider trigger = door.GetComponent<BoxCollider>();

        // Assert : Détection du joueur
        Assert.IsNotNull(trigger, $"{doorName} : BoxCollider manquant");
        Assert.IsTrue(trigger.isTrigger, $"{doorName} : le BoxCollider doit être un trigger");

        // Act : Script, son et effet
        DoorController controller = door.GetComponent<DoorController>();

        // Assert : Script, son et effet
        Assert.IsNotNull(controller, $"{doorName} : DoorController manquant");
        Assert.IsNotNull(controller.doorOpen, $"{doorName} : son d'ouverture manquant");
        Assert.IsNotNull(controller.doorClosed, $"{doorName} : son de fermeture manquant");
        Assert.IsNotNull(controller.dustEffect, $"{doorName} : effet de poussière manquant");
        Assert.IsNotNull(door.GetComponent<AudioSource>(), $"{doorName} : AudioSource manquant");



    }
}

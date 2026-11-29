using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class PlayerEditModeTests {
    private const string ScenePath = "Assets/Scenes/PrincipaleScene.unity";
    private const string PlayerName = "Player";
    private const string HammerPrefabPath = "Assets/Mohamed/Prefabs/hammer Variant.prefab";

    [Test]
    public void TestPlayerConfig()
    {
        // Arrange
        SceneAsset sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath);
        Assert.IsNotNull(sceneAsset, $"Aucune scène trouvée à {ScenePath}");
        EditorSceneManager.OpenScene(ScenePath);

        GameObject player = GameObject.Find(PlayerName);
        Assert.IsNotNull(player, $"{PlayerName} n'a pas été trouvé dans la scène.");

        // Act : Déplacement et audio de pas
        PlayerController playerController = player.GetComponent<PlayerController>();
        GameObject mainCameraObj = GameObject.Find("Main Camera");
        AudioSource cameraAudio = mainCameraObj != null ? mainCameraObj.GetComponent<AudioSource>() : null;

        // Assert : Déplacement et audio de pas
        Assert.IsNotNull(playerController, $"{PlayerName} : PlayerController manquant");
        Assert.Greater(playerController.speed, 0f, $"{PlayerName} : speed doit être supérieur à 0");
        Assert.IsNotNull(playerController.audioFootsteps, $"{PlayerName} : audioFootsteps manquant sur PlayerController");
        Assert.IsNotNull(mainCameraObj, $"{PlayerName} : 'Main Camera' introuvable dans la scène");
        Assert.IsNotNull(cameraAudio, $"{PlayerName} : AudioSource manquant sur 'Main Camera'");

        // Act : Caméra et rotation
        MouseLook mouseLook = player.GetComponentInChildren<MouseLook>(true);

        // Assert : Caméra et rotation
        Assert.IsNotNull(mouseLook, $"{PlayerName} : MouseLook manquant");
        Assert.Greater(mouseLook.mouseSensitivity, 0f, $"{PlayerName} : mouseSensitivity doit être supérieur à 0");
        Assert.IsNotNull(mouseLook.playerBody, $"{PlayerName} : playerBody non assigné sur MouseLook");

        // Act : Équipement et attaque
        ItemEquip itemEquip = player.GetComponent<ItemEquip>();
        WeaponAttack weaponAttack = player.GetComponentInChildren<WeaponAttack>(true);
        GameObject leftHand = GameObject.Find("LeftHand");
        GameObject rightHand = GameObject.Find("RightHand");

        // Assert : Équipement et attaque
        Assert.IsNotNull(itemEquip, $"{PlayerName} : ItemEquip manquant");
        Assert.IsNotNull(leftHand, $"{PlayerName} : 'LeftHand' introuvable dans la scène");
        Assert.IsNotNull(rightHand, $"{PlayerName} : 'RightHand' introuvable dans la scène");
        Assert.IsNotNull(itemEquip.inventory, $"{PlayerName} : inventory non assigné sur ItemEquip");
        Assert.GreaterOrEqual(itemEquip.inventory.Length, 2, $"{PlayerName} : inventory doit contenir au moins 2 objets (lampe et arme)");
        Assert.IsNotNull(itemEquip.inventory[0], $"{PlayerName} : inventory[0] (lampe) non assigné");
        Assert.IsNotNull(itemEquip.inventory[1], $"{PlayerName} : inventory[1] (arme) non assigné");
        Assert.IsNotNull(weaponAttack, $"{PlayerName} : WeaponAttack manquant");
        Assert.IsNotNull(weaponAttack.attackHintUI, $"{PlayerName} : attackHintUI non assigné sur WeaponAttack du Player");
    }

    [Test]
    public void TestHammerConfig()
    {
        // Arrange : Chargement du prefab du marteau
        GameObject hammerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(HammerPrefabPath);
        Assert.IsNotNull(hammerPrefab, $"Prefab du marteau introuvable à {HammerPrefabPath}");

        // Act : Particules et audio de swing (sur le prefab du marteau)
        HammerSwing hammerSwing = hammerPrefab.GetComponentInChildren<HammerSwing>(true);
        SwingAudio swingAudio = hammerPrefab.GetComponentInChildren<SwingAudio>(true);

        // Assert : Particules et audio de swing
        Assert.IsNotNull(hammerSwing, "Hammer : HammerSwing manquant sur le prefab du marteau");
        Assert.IsNotNull(hammerSwing.swingParticles, "Hammer : swingParticles non assigné sur HammerSwing");
        Assert.IsNotNull(swingAudio, "Hammer : SwingAudio manquant sur le prefab du marteau");
        Assert.IsNotNull(swingAudio.attackAudio, "Hammer : attackAudio non assigné sur SwingAudio");
    }
}
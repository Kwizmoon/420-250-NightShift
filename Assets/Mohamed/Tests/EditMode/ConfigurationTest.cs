using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class PlayerEditModeTests {
    private const string ScenePath = "Assets/Scenes/PrincipaleScene.unity";
    private const string PlayerName = "Player";
    private const float MinSensitivity = 0.01f;
    private const float MaxSensitivity = 10f;

    // Ouvre la scène et retourne le joueur
    private GameObject OpenSceneAndFindPlayer()
    {
        Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath), $"Aucune scène trouvée à {ScenePath}");
        EditorSceneManager.OpenScene(ScenePath);

        GameObject player = GameObject.Find(PlayerName);
        Assert.IsNotNull(player, $"{PlayerName} n'a pas été trouvé dans la scène.");
        return player;
    }

    [Test]
    public void TestPlayerMovementConfig()
    {
        GameObject player = OpenSceneAndFindPlayer();
        PlayerController controller = player.GetComponent<PlayerController>();
        GameObject mainCamera = GameObject.Find("Main Camera");

        Assert.IsNotNull(controller, "PlayerController manquant");
        // speed est écrasé dans Update, donc on vérifie plutôt que les touches existent
        Assert.Greater(controller.moveAction.bindings.Count, 0, "moveAction sans touche assignée");
        Assert.IsNotNull(controller.audioFootsteps, "audioFootsteps manquant");
        Assert.IsNotNull(mainCamera, "'Main Camera' introuvable");
        Assert.IsNotNull(mainCamera.GetComponent<AudioSource>(), "AudioSource manquant sur 'Main Camera'");
    }

    [Test]
    public void TestMouseLookConfig()
    {
        GameObject player = OpenSceneAndFindPlayer();
        MouseLook mouseLook = player.GetComponentInChildren<MouseLook>(true);

        Assert.IsNotNull(mouseLook, "MouseLook manquant");
        // Une plage plutôt que > 0 : détecte une sensibilité trop élevée (ex. 50)
        Assert.GreaterOrEqual(mouseLook.mouseSensitivity, MinSensitivity, "mouseSensitivity trop basse");
        Assert.LessOrEqual(mouseLook.mouseSensitivity, MaxSensitivity, "mouseSensitivity trop haute");
        Assert.IsNotNull(mouseLook.playerBody, "playerBody non assigné");
        Assert.IsTrue(mouseLook.transform.IsChildOf(mouseLook.playerBody),
            "La caméra doit être enfant de playerBody");
    }

    [Test]
    public void TestEquipConfig()
    {
        GameObject player = OpenSceneAndFindPlayer();
        ItemEquip itemEquip = player.GetComponent<ItemEquip>();
        Camera camera = player.GetComponentInChildren<Camera>(true);

        Assert.IsNotNull(itemEquip, "ItemEquip manquant");
        Assert.GreaterOrEqual(itemEquip.inventory.Length, 2, "inventory doit contenir au moins 2 objets");
        Assert.IsNotNull(itemEquip.inventory[0], "inventory[0] (lampe) non assigné");
        Assert.IsNotNull(itemEquip.inventory[1], "inventory[1] (arme) non assigné");
        Assert.IsNotNull(GameObject.Find("LeftHand"), "'LeftHand' introuvable");
        Assert.IsNotNull(camera, "Aucune caméra sous Player");
        // WeaponAttack cherche RightHand directement sous la caméra
        Assert.IsNotNull(camera.transform.Find("RightHand"), "'RightHand' doit être enfant de la caméra");
    }

    [Test]
    public void TestAttackHintConfig()
    {
        GameObject player = OpenSceneAndFindPlayer();
        WeaponAttack weaponAttack = player.GetComponentInChildren<WeaponAttack>(true);

        Assert.IsNotNull(weaponAttack, "WeaponAttack manquant");
        Assert.IsNotNull(weaponAttack.attackHintUI, "attackHintUI non assigné");
    }

    [Test]
    public void TestHammerConfig()
    {
        GameObject player = OpenSceneAndFindPlayer();
        GameObject hammer = player.GetComponent<ItemEquip>().inventory[1];
        Assert.IsNotNull(hammer, "inventory[1] non assigné");

        // WeaponAttack lit ces composants sur la racine de l'arme
        HammerSwing swing = hammer.GetComponent<HammerSwing>();
        Animator animator = hammer.GetComponent<Animator>();
        SwingAudio audio = hammer.GetComponentInChildren<SwingAudio>(true);

        Assert.IsNotNull(swing, "HammerSwing doit être sur la racine du marteau");
        Assert.IsNotNull(swing.swingParticles, "swingParticles non assigné");
        Assert.IsNotNull(audio, "SwingAudio manquant");
        Assert.IsNotNull(audio.attackAudio, "attackAudio non assigné");
        Assert.IsNotNull(animator, "Animator doit être sur la racine du marteau");
        Assert.IsNotNull(animator.runtimeAnimatorController, "Animator sans controller assigné");
    }
}
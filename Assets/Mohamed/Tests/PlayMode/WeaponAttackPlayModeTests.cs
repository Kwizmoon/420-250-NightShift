using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class WeaponAttackPlayModeTests {
    
    private const string ScenePath = "Assets/Scenes/PrincipaleScene.unity";
    private const string RightHandName = "RightHand";

    private IEnumerator LoadScene()
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(ScenePath, LoadSceneMode.Single);
        while (!op.isDone)
        {
            yield return null;
        }
        yield return null; // laisse Start() s'exécuter
    }

    // Crée un marteau factice (Animator + HammerSwing) dans la main droite
    private GameObject EquipHammer()
    {
        GameObject rightHand = GameObject.Find(RightHandName);
        Assert.IsNotNull(rightHand, $"{RightHandName} est absente de la scène");

        GameObject hammer = new GameObject("Hammer");
        hammer.AddComponent<Animator>();
        hammer.AddComponent<HammerSwing>();
        hammer.transform.SetParent(rightHand.transform);
        return hammer;
    }

    [UnityTest]
    // Sans arme équipée, l'indice d'attaque reste caché
    public IEnumerator TestHintHiddenWhenNoWeaponEquipped()
    {
        // Arrange
        yield return LoadScene();
        WeaponAttack weaponAttack = Object.FindFirstObjectByType<WeaponAttack>();
        Assert.IsNotNull(weaponAttack, "WeaponAttack est absent de la scène");

        // Act
        yield return null;

        // Assert
        Assert.IsFalse(weaponAttack.attackHintUI.activeSelf, "L'indice doit être caché sans marteau");
    }

    [UnityTest]
    // Avec le marteau équipé, l'indice s'affiche
    public IEnumerator TestHintShownWhenHammerEquipped()
    {
        // Arrange
        yield return LoadScene();
        WeaponAttack weaponAttack = Object.FindFirstObjectByType<WeaponAttack>();
        Assert.IsNotNull(weaponAttack, "WeaponAttack est absent de la scène");

        // Act : équipe le marteau et laisse Update() actualiser l'indice
        EquipHammer();
        yield return null;

        // Assert
        Assert.IsTrue(weaponAttack.attackHintUI.activeSelf, "L'indice doit être visible avec le marteau");
    }

    [UnityTest]
    // Après la 1re attaque, l'indice disparaît et ne revient pas si on rééquipe le marteau
    public IEnumerator TestHintHiddenAfterFirstAttack()
    {
        // Arrange
        yield return LoadScene();
        WeaponAttack weaponAttack = Object.FindFirstObjectByType<WeaponAttack>();
        Assert.IsNotNull(weaponAttack, "WeaponAttack est absent de la scène");

        GameObject hammer = EquipHammer();
        yield return null;
        Assert.IsTrue(weaponAttack.attackHintUI.activeSelf, "L'indice doit être visible avant l'attaque");

        // Act : attaque
        weaponAttack.TriggerWeaponAttack();
        yield return null;

        // Assert : indice caché
        Assert.IsFalse(weaponAttack.attackHintUI.activeSelf, "L'indice doit disparaître après l'attaque");

        // Act : range puis rééquipe le marteau
        Object.Destroy(hammer);
        yield return null;
        EquipHammer();
        yield return null;

        // Assert : l'indice ne revient pas
        Assert.IsFalse(weaponAttack.attackHintUI.activeSelf, "L'indice ne doit pas revenir");
    }
}

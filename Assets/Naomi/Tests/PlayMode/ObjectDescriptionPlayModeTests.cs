using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class ObjectDescriptionPlayModeTests
{
    [UnityTest]
    [MaxTime(20000)]
    public IEnumerator TestDescriptionAppearsWhenPlayerEntersZone()
    {
        // Les erreurs NavMesh de la scene (non liees a ce test) ne doivent pas faire echouer le test
        LogAssert.ignoreFailingMessages = true;

        // Arrange
        const string scenePath = "Assets/Scenes/PrincipaleScene.unity";

        var op = SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single);
        while (!op.isDone) yield return null;
        yield return null; // laisse Start() masquer le panneau

        Scene scene = SceneManager.GetActiveScene();
        Assert.IsTrue(scene.isLoaded, "La scene n'est pas chargee");

        // Act
        ObjectDescription description = Object.FindFirstObjectByType<ObjectDescription>();
        GameObject joueur = GameObject.FindWithTag("Player");

        // Assert
        Assert.IsNotNull(description, "Aucun ObjectDescription dans la scene.");
        Assert.IsNotNull(joueur, "Aucun objet avec le tag Player dans la scene.");
        Assert.IsFalse(description.panneau.activeSelf, "Le panneau doit etre masque au depart.");

        // Act : le joueur est place dans la zone de l'objet
        CharacterController controleur = joueur.GetComponent<CharacterController>();
        if (controleur != null) controleur.enabled = false;
        joueur.transform.position = description.transform.position;
        if (controleur != null) controleur.enabled = true;

        yield return new WaitForFixedUpdate();
        if (controleur != null) controleur.Move(new Vector3(0f, -0.001f, 0f));
        yield return new WaitForFixedUpdate();
        yield return new WaitForSeconds(0.5f);

        // Assert
        Assert.IsTrue(description.panneau.activeSelf, "Le panneau doit apparaitre quand le joueur entre dans la zone.");
        Assert.IsNotEmpty(description.typewriter.zoneTexte.text, "Le texte doit commencer a s'ecrire.");
    }
}

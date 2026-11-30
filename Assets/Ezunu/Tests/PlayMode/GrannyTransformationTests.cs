using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// Test de jeu (PlayMode) : la granny se transforme pendant l'exécution,
// termine sa transformation, puis réagit au joueur.
public class GrannyTransformationTests
{
    private const float DureeTransformation = 0.5f;
    private const float DelaiMax = 3f;

    private GameObject racine;
    private GameObject humain;
    private GameObject monstre;
    private GameObject joueur;
    private GameObject objetGameManager;
    private GrannyEnemyController granny;

    [SetUp]
    public void SetUp()
    {
        GameRules.IsGameOver = false;

        // GameManager laissé inactif : on a juste besoin d'une référence non nulle.
        objetGameManager = new GameObject("GameManager_Test");
        objetGameManager.SetActive(false);
        GameManager gameManager = objetGameManager.AddComponent<GameManager>();

        joueur = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        joueur.name = "Joueur_Test";
        joueur.tag = "Player";

        // La granny est construite inactive pour que Start() s'exécute après Configurer().
        racine = new GameObject("Granny_Test");
        racine.SetActive(false);
        racine.AddComponent<BoxCollider>().isTrigger = true;
        Rigidbody corps = racine.AddComponent<Rigidbody>();
        corps.isKinematic = true;
        corps.useGravity = false;

        humain = new GameObject("FormeHumaine");
        humain.transform.SetParent(racine.transform, false);
        monstre = new GameObject("FormeMonstre");
        monstre.transform.SetParent(racine.transform, false);

        granny = racine.AddComponent<GrannyEnemyController>();
        granny.Configurer(joueur.transform, gameManager, humain, monstre, DureeTransformation);
    }

    [TearDown]
    public void TearDown()
    {
        Object.Destroy(racine);
        Object.Destroy(joueur);
        Object.Destroy(objetGameManager);
        GameRules.IsGameOver = false;
    }

    [UnityTest]
    public IEnumerator Activer_TransformeLaGrannyPuisLaMetEnAttente()
    {
        joueur.transform.position = new Vector3(0f, 0f, -20f); // loin, derrière la granny
        racine.SetActive(true);
        yield return null; // laisse Start() s'exécuter

        Assert.IsTrue(humain.activeSelf, "Au départ, la forme humaine doit être visible.");
        Assert.IsFalse(monstre.activeSelf, "Au départ, le monstre doit être caché.");
        Assert.IsFalse(granny.EstActive);

        granny.Activer();

        Assert.IsFalse(humain.activeSelf, "Après Activer(), la forme humaine doit disparaître.");
        Assert.IsTrue(monstre.activeSelf, "Après Activer(), le monstre doit apparaître.");
        Assert.AreEqual(GrannyState.Transformation, granny.Etat);

        yield return AttendreEtat(GrannyState.Attente);

        Assert.AreEqual(GrannyState.Attente, granny.Etat,
            "Après la durée de transformation, la granny doit passer en Attente.");
    }

    [UnityTest]
    public IEnumerator Activer_JoueurDevant_LaGrannyLePoursuitEtSApproche()
    {
        joueur.transform.position = new Vector3(0f, 0f, 8f); // devant, dans la vision du monstre
        racine.SetActive(true);
        yield return null;

        float distanceDepart = Vector3.Distance(racine.transform.position, joueur.transform.position);

        granny.Activer();
        yield return AttendreEtat(GrannyState.Poursuite);
        Assert.AreEqual(GrannyState.Poursuite, granny.Etat, "La granny devrait poursuivre le joueur visible.");

        yield return new WaitForSeconds(0.3f);

        float distanceApres = Vector3.Distance(racine.transform.position, joueur.transform.position);
        Assert.Less(distanceApres, distanceDepart, "La granny devrait s'être rapprochée du joueur.");
    }

    // Attend un état avec une limite de temps, au lieu d'un délai fixe fragile.
    private IEnumerator AttendreEtat(GrannyState etatVoulu)
    {
        float temps = 0f;
        while (granny.Etat != etatVoulu && temps < DelaiMax)
        {
            temps += Time.deltaTime;
            yield return null;
        }
    }
}

using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class PlayModeTests
{
    private const string ScenePath = "Assets/Bao/Scene/Scene.unity";
    private const string OpenParameter = "IsOpen";
    private const float ClosedAngle = 0f;
    private const float OpenAngle = 90f;
    private const float AngleTolerance = 1f;
    private const float AnimationDuration = 2f;

    private IEnumerator LoadScene()
    {
        AsyncOperation op = SceneManager.LoadSceneAsync(ScenePath, LoadSceneMode.Single);
        while (!op.isDone)
        {
            yield return null;
        }
        yield return null;
    }

    // Rotation locale de la porte autour du Y
    private float GetDoorAngle(GameObject door)
    {
        return Mathf.DeltaAngle(0f, door.transform.localEulerAngles.y);
    }

    [UnityTest]

    // Charge la scène et met le paramètre IsOpen à true. Elle ouvre et le test vérifie l'angle après 2 sec
    public IEnumerator TestDoorOpensWhenOpenParameterIsTrue(
        [Values("DoorHandle", "DoorHandle (1)", "DoorHandle (2)", "DoorHandle (3)", "DoorHandle (4)")] string doorName)
    {
        // Arrange
        // Charge la scène
        yield return LoadScene();
        GameObject door = GameObject.Find(doorName);
        Assert.IsNotNull(door, $"{doorName} n'a pas été trouvée dans la scène.");

        // Act + Assert : Porte fermée au départ -> Porte à 0 
        Assert.AreEqual(ClosedAngle, GetDoorAngle(door), AngleTolerance, $"{doorName} doit être fermée au départ");

        // Act : Ouverture de la porte
        door.GetComponent<Animator>().SetBool(OpenParameter, true);

        // Vérifie l'angle après 2 sec
        yield return new WaitForSeconds(AnimationDuration); 

        // Assert où OpenAngle = 90 et va chercher l'angle de la porte qui devrait être 90
        Assert.AreEqual(OpenAngle, GetDoorAngle(door), AngleTolerance, $"{doorName} doit être ouverte");
    }
    [UnityTest]
    public IEnumerator TestDoorStaysClosedWhenNoInteraction(
        [Values("DoorHandle", "DoorHandle (1)", "DoorHandle (2)",
                "DoorHandle (3)", "DoorHandle (4)")] string doorName)
    {
        // Arrange
        yield return LoadScene();
        GameObject door = GameObject.Find(doorName);
        Assert.IsNotNull(door, $"{doorName} est absent de la scène");

        // Act
        yield return new WaitForSeconds(AnimationDuration);

        // Assert
        Assert.AreEqual(ClosedAngle, GetDoorAngle(door), AngleTolerance,
            $"{doorName} ne doit pas bouger seule");
    }



}

using UnityEngine;

public static class GrannyVision
{
    public static bool EstDansChampDeVision(Vector3 origine, Vector3 avant, Vector3 cible,
                                            float distanceMax, float angleTotal)
    {
        Vector3 versCible = cible - origine;
        versCible.y = 0f;
        avant.y = 0f;

        if (versCible.magnitude > distanceMax) return false;
        if (versCible.sqrMagnitude < 0.0001f) return true;  
        if (avant.sqrMagnitude < 0.0001f) return false;      

        float angle = Vector3.Angle(avant, versCible);
        return angle <= angleTotal / 2f;
    }

   
    public static bool EstDansLaisse(Vector3 position, Vector3 centre, float rayon)
    {
        Vector3 decalage = position - centre;
        decalage.y = 0f;
        return decalage.magnitude <= rayon;
    }
}
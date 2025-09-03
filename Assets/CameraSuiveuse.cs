using UnityEngine;

public class CameraSuiveuse : MonoBehaviour
{
    public Transform cible;   // l'objet à suivre (ton cube)
    public Vector3 offset;    // décalage par rapport à la cible

    void LateUpdate()
    {
        // Position de la caméra = position de la cible + décalage
        transform.position = cible.position + offset;

        // Toujours regarder la cible
        transform.LookAt(cible);
    }
}

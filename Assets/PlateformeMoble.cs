using UnityEngine;

public class PlateformeMobile : MonoBehaviour
{
    public Vector3 pointA;   // premier point
    public Vector3 pointB;   // deuxième point
    public float vitesse = 2f; // vitesse du mouvement
    private bool allerVersB = true;

    void Update()
    {
        // Choisir la destination
        Vector3 cible = allerVersB ? pointB : pointA;

        // Déplacer la plateforme vers la cible
        transform.position = Vector3.MoveTowards(transform.position, cible, vitesse * Time.deltaTime);

        // Si on est arrivé à destination, on change de direction
        if (Vector3.Distance(transform.position, cible) < 0.1f)
        {
            allerVersB = !allerVersB;
        }
    }
}

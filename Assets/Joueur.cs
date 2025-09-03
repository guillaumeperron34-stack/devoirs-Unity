using UnityEngine;

public class Joueur : MonoBehaviour
{
    [Header("Déplacement")]
    public float vitesse = 5f;          // force horizontale
    private Rigidbody rb;

    [Header("Saut")]
    public float forceSaut = 7f;        // intensité du saut
    public Transform pointSol;          // empty sous le cube
    public float rayonSol = 0.2f;       // rayon de détection
    public LayerMask solMask;           // layer "Sol"
    private bool estAuSol;
    private bool doubleSautDisponible;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // --- Déplacement horizontal ---
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(horizontal, 0, vertical);
        rb.AddForce(direction * vitesse);

        // --- Détection du sol ---
        estAuSol = Physics.CheckSphere(pointSol.position, rayonSol, solMask);

        if (estAuSol)
        {
            doubleSautDisponible = true; // recharge le double saut
        }

        // --- Saut ---
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (estAuSol) // saut normal
            {
                rb.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);
            }
            else if (doubleSautDisponible) // double saut
            {
                rb.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);
                doubleSautDisponible = false;
            }
        }
    }

    // --- Gestion des plateformes mobiles ---
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Plateforme"))
        {
            transform.SetParent(collision.transform, true); // garde l'échelle du joueur
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Plateforme"))
        {
            transform.SetParent(null); // libère le joueur
        }
    }
}

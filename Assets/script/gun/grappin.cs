using UnityEngine;
// On a supprimé UnityStandardAssets qui créait l'erreur
using StarterAssets;

public class GrapplingHook : MonoBehaviour
{
    [Header("Configuration")]
    public GameObject hookObj;
    public Transform mainCamera;
    public float speed = 25f; // Augmenté pour l'effet de vitesse
    public float maxDistance = 55f;

    private ThirdPersonController playerController;
    private CharacterController cc;
    private Rigidbody rb;

    private Vector3 grapplePoint;
    private GameObject hookTmp;
    private bool isSecured = false;
    private bool firedHook = false;

    void Start()
    {
        // On récupère les composants du nouveau Starter Assets
        playerController = GetComponent<ThirdPersonController>();
        cc = GetComponent<CharacterController>();
        rb = GetComponent<Rigidbody>();

        if (rb != null) rb.isKinematic = true;
    }

    void Update()
    {
        // TIRER : Clic Droit
        if (Input.GetKeyDown(KeyCode.Mouse1) && !firedHook && !isSecured)
        {
            LaunchHook();
        }

        // ANNULER / LÂCHER : Clic Gauche ou si on est arrivé
        if (isSecured && Input.GetKeyDown(KeyCode.Mouse0))
        {
            Unhook();
        }

        // 1. Le crochet vole vers le mur
        if (firedHook && hookTmp != null)
        {
            hookTmp.transform.position = Vector3.MoveTowards(hookTmp.transform.position, grapplePoint, speed * 2 * Time.deltaTime);
            if (Vector3.Distance(hookTmp.transform.position, grapplePoint) < 0.1f)
            {
                firedHook = false;
                isSecured = true;
            }
        }

        // 2. Le joueur est tiré vers le crochet
        if (isSecured)
        {
            // On désactive la gravité du controller StarterAssets pour ne pas tomber
            transform.position = Vector3.MoveTowards(transform.position, grapplePoint, speed * Time.deltaTime);

            if (Vector3.Distance(transform.position, grapplePoint) < 1.5f)
            {
                Unhook();
            }
        }
    }

    private void LaunchHook()
    {
        Ray ray = new Ray(mainCamera.position, mainCamera.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            if (hit.collider.CompareTag("Hookable") || hit.collider.gameObject.layer == LayerMask.NameToLayer("Grappable"))
            {
                grapplePoint = hit.point;
                firedHook = true;

                // Désactive le mouvement pour éviter le freeze "inactive controller"
                if (cc != null) cc.enabled = false;

                hookTmp = Instantiate(hookObj);
                hookTmp.transform.position = transform.position + Vector3.up;
                hookTmp.transform.LookAt(grapplePoint);
            }
        }
    }

    private void Unhook()
    {
        isSecured = false;
        firedHook = false;
        if (hookTmp != null) Destroy(hookTmp);

        // On réactive le controller pour remarcher
        if (cc != null) cc.enabled = true;
    }
}
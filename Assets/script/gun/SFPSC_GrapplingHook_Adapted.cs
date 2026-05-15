using UnityEngine;
using StarterAssets;
using UnityEngine.InputSystem;
using System.Reflection; // Nécessaire pour accéder aux variables privées du contrôleur

public class SFPSC_GrapplingHook_Adapted : MonoBehaviour
{
    private ThirdPersonController _tpc;
    private CharacterController _controller;
    private GameObject _mainCamera;
    private FieldInfo _verticalVelocityField;

    [Header("Properties")]
    public float maxGrappleDistance = 50.0f;
    public float hookSpeed = 40.0f; // Vitesse augmentée pour un meilleur feeling
    public float distanceToStop = 2.5f;
    public LayerMask layerMask;

    [Header("Rope Visual")]
    public SFPSC_Rope rope;

    private bool isGrappling = false;
    private Transform locationAnchor;

    private void Start()
    {
        _tpc = GetComponent<ThirdPersonController>();
        _controller = GetComponent<CharacterController>();
        _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");

        // On va chercher la variable privée "_verticalVelocity" du script d'Unity
        if (_tpc != null)
        {
            _verticalVelocityField = typeof(ThirdPersonController).GetField("_verticalVelocity", BindingFlags.NonPublic | BindingFlags.Instance);
        }
    }

    private void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            StartGrapple();
        }

        if (Mouse.current.rightButton.wasReleasedThisFrame && isGrappling)
        {
            StopGrapple();
        }

        if (isGrappling)
        {
            ExecuteGrapple();
        }
    }

    private void StartGrapple()
    {
        RaycastHit hit;
        if (Physics.Raycast(_mainCamera.transform.position, _mainCamera.transform.forward, out hit, maxGrappleDistance, layerMask))
        {
            isGrappling = true;

            locationAnchor = new GameObject("GrappleAnchor").transform;
            locationAnchor.position = hit.point;
            locationAnchor.parent = hit.collider.transform;

            if (rope != null)
            {
                rope.Grapple(transform.position, hit.point);
            }
        }
    }

    private void ExecuteGrapple()
    {
        if (locationAnchor == null) return;

        // --- LA MAGIE ANTI-GRAVITÉ ---
        // On force la vitesse de chute à 0 à chaque frame du grappin
        if (_verticalVelocityField != null && _tpc != null)
        {
            _verticalVelocityField.SetValue(_tpc, 0f);
        }

        Vector3 dir = (locationAnchor.position - transform.position).normalized;
        float distance = Vector3.Distance(transform.position, locationAnchor.position);

        if (distance > distanceToStop)
        {
            // On déplace le perso vers le point d'ancrage
            // On ajoute un petit bonus 'up' constant pour compenser le CharacterController
            Vector3 movement = (dir + (Vector3.up * 0.1f)) * hookSpeed * Time.deltaTime;
            _controller.Move(movement);

            if (rope != null)
            {
                rope.UpdateStart(transform.position);
                rope.UpdateGrapple();
            }
        }
        else
        {
            StopGrapple();
        }
    }

    private void StopGrapple()
    {
        isGrappling = false;
        if (locationAnchor != null) Destroy(locationAnchor.gameObject);
        if (rope != null) rope.UnGrapple();

        // Petit boost vers le haut en lâchant pour éviter de tomber d'un coup
        if (_verticalVelocityField != null && _tpc != null)
        {
            _verticalVelocityField.SetValue(_tpc, 2.0f);
        }
    }
}
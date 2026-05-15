using StarterAssets;
using UnityEngine;
// On ajoute cette ligne pour pouvoir utiliser le nouveau système d'entrée d'Unity
using UnityEngine.InputSystem;

public class DoubleJump : MonoBehaviour
{
    private CharacterController controller;

    [Header("Réglages du Saut")]
    public float jumpForce = 7f;
    public int maxJumps = 2;

    private int jumpsRemaining;
    private Vector3 velocity;
    private float gravity = -9.81f;
    private bool isGrounded;

    // Référence vers le script d'entrées du Starter Assets
    private StarterAssetsInputs _input;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        _input = GetComponent<StarterAssetsInputs>();
        jumpsRemaining = maxJumps;
    }

    void Update()
    {
        if (controller == null) return;

        isGrounded = controller.isGrounded;

        if (isGrounded)
        {
            jumpsRemaining = maxJumps;
            if (velocity.y < 0)
            {
                velocity.y = -2f;
            }
        }

        // On écoute le nouveau système d'entrées du Starter Assets
        if (_input != null && _input.jump)
        {
            if (isGrounded || jumpsRemaining > 0)
            {
                PerformJump();
            }

            // Très important : on remet la variable de saut à "false" 
            // pour ne pas sauter en boucle infinie
            _input.jump = false;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void PerformJump()
    {
        velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
        jumpsRemaining--;
        Debug.Log("Saut effectué ! Sauts restants : " + jumpsRemaining);
    }
}
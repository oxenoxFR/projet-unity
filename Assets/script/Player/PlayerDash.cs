using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class PlayerDash : MonoBehaviour
{
    private CharacterController _controller;

    [Header("Contrôles")]
    public Key dashKey = Key.E; // Plus besoin de taper du texte, on choisit dans une liste !

    [Header("Réglages du Dash")]
    public float dashSpeed = 25f;
    public float dashTime = 0.15f;
    public float dashCooldown = 1f;

    private bool _isDashing = false;
    private bool _canDash = true;

    void Start()
    {
        _controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // Utilisation de la touche choisie
        if (keyboard[dashKey].wasPressedThisFrame && _canDash && !_isDashing)
        {
            StartCoroutine(Dash());
        }
    }

    IEnumerator Dash()
    {
        _canDash = false;
        _isDashing = true;

        Vector3 dashDirection = transform.forward;
        float startTime = Time.time;

        while (Time.time < startTime + dashTime)
        {
            _controller.Move(dashDirection * dashSpeed * Time.deltaTime);
            yield return null;
        }

        _isDashing = false;
        yield return new WaitForSeconds(dashCooldown);
        _canDash = true;
    }
}
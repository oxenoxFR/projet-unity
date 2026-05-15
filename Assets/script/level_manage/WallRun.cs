using UnityEngine;
using StarterAssets;
using System.Reflection;

public class WallRun_For_StarterAssets : MonoBehaviour
{
    private CharacterController _controller;
    private GameObject _mainCamera;
    private ThirdPersonController _tpc;
    private StarterAssetsInputs _input;

    [Header("Détection")]
    public LayerMask wallLayer;
    public float maxDistanceToWall = 1.0f;
    public Transform raycastAnchor;

    [Header("Paramètres")]
    public float wallRunSpeed = 12f;
    public float wallGravity = 0.5f;

    [Header("Wall Jump")]
    public float wallJumpForce = 12f;
    public float wallJumpUpForce = 8f;

    private bool _isWallRunning = false;
    private Vector3 _wallNormal;
    private float _currentTilt = 0f;

    void Start()
    {
        _controller = GetComponent<CharacterController>();
        _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        _tpc = GetComponent<ThirdPersonController>();
        _input = GetComponent<StarterAssetsInputs>();
    }

    void Update()
    {
        CheckWall();

        if (_isWallRunning)
        {
            ApplyWallRunMovement();

            if (_input.jump)
            {
                WallJump();
            }
        }

        ApplyCameraTilt();
    }

    void WallJump()
    {
        _input.jump = false;
        Vector3 jumpDirection = (_wallNormal * wallJumpForce) + (Vector3.up * wallJumpUpForce);

        SetVerticalVelocity(wallJumpUpForce);
        SetWallRunState(false);

        _controller.Move(jumpDirection * Time.deltaTime * 10f);
    }

    void CheckWall()
    {
        bool hitRight = Physics.Raycast(raycastAnchor.position, transform.right, out RaycastHit rightHit, maxDistanceToWall, wallLayer);
        bool hitLeft = Physics.Raycast(raycastAnchor.position, -transform.right, out RaycastHit leftHit, maxDistanceToWall, wallLayer);

        if ((hitRight || hitLeft) && !_controller.isGrounded)
        {
            if (!_isWallRunning) SetWallRunState(true);
            _wallNormal = hitRight ? rightHit.normal : leftHit.normal;
            _currentTilt = hitRight ? 15f : -15f;
        }
        else
        {
            if (_isWallRunning) SetWallRunState(false);
            _currentTilt = 0;
        }
    }

    void SetWallRunState(bool state)
    {
        if (_isWallRunning && !state)
        {
            Vector3 wallForward = Vector3.Cross(_wallNormal, transform.up);
            if ((transform.forward - wallForward).magnitude > (transform.forward - -wallForward).magnitude)
                wallForward = -wallForward;

            Vector3 exitImpulse = (wallForward * wallRunSpeed) + (Vector3.up * 2f);
            _controller.Move(exitImpulse * Time.deltaTime);

            SetVerticalVelocity(2.0f);
        }

        _isWallRunning = state;

        // --- LA LIGNE QUI BLOQUAIT EST ICI (MISE EN COMMENTAIRE) ---
        // if (_tpc != null) _tpc.isWallRunning = state;
    }

    void SetVerticalVelocity(float velocity)
    {
        if (_tpc == null) return;
        FieldInfo vVelField = typeof(ThirdPersonController).GetField("_verticalVelocity", BindingFlags.NonPublic | BindingFlags.Instance);
        if (vVelField != null)
        {
            vVelField.SetValue(_tpc, velocity);
        }
    }

    void ApplyWallRunMovement()
    {
        Vector3 wallForward = Vector3.Cross(_wallNormal, transform.up);
        if ((transform.forward - wallForward).magnitude > (transform.forward - -wallForward).magnitude)
            wallForward = -wallForward;

        Vector3 moveVec = (wallForward * wallRunSpeed) + (Vector3.down * wallGravity);
        _controller.Move(moveVec * Time.deltaTime);
    }

    void ApplyCameraTilt()
    {
        if (_mainCamera == null) return;
        Quaternion targetRotation = Quaternion.Euler(_mainCamera.transform.localEulerAngles.x, _mainCamera.transform.localEulerAngles.y, _currentTilt);
        _mainCamera.transform.localRotation = Quaternion.Lerp(_mainCamera.transform.localRotation, targetRotation, Time.deltaTime * 5f);
    }
}
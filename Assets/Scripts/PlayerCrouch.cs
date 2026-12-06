
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCrouch : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Transform cameraOffset;

    [Header("Alturas")]
    [SerializeField] private float standingHeight = 1.72f;
    [SerializeField] private float crouchingHeight = 1.10f;

    [Header("Velocidad")]
    [SerializeField] private float crouchSpeed = 5f;

    private float standingCameraY;
    private float crouchingCameraY;
    private float currentCameraY;

    private void Start()
    {
        if (characterController == null)
            characterController = GetComponent<CharacterController>();

        if (characterController == null || cameraOffset == null)
        {
            Debug.LogError("Faltan referencias en PlayerCrouch.", this);
            enabled = false;
            return;
        }

        standingHeight = characterController.height;
        standingCameraY = cameraOffset.localPosition.y;

        crouchingCameraY = standingCameraY -
                           (standingHeight - crouchingHeight);

        currentCameraY = standingCameraY;
    }

    private void Update()
    {
        bool crouchPressed = Keyboard.current != null &&
                             Keyboard.current.cKey.isPressed;

        float targetHeight = crouchPressed
            ? crouchingHeight
            : standingHeight;

        float targetCameraY = crouchPressed
            ? crouchingCameraY
            : standingCameraY;

        characterController.height = Mathf.Lerp(
            characterController.height,
            targetHeight,
            Time.deltaTime * crouchSpeed
        );

        Vector3 center = characterController.center;
        center.y = characterController.height / 2f;
        characterController.center = center;

        currentCameraY = Mathf.Lerp(
            currentCameraY,
            targetCameraY,
            Time.deltaTime * crouchSpeed
        );

        Vector3 cameraPosition = cameraOffset.localPosition;
        cameraPosition.y = currentCameraY;
        cameraOffset.localPosition = cameraPosition;
    }
}

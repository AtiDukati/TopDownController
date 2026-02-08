using UnityEngine;
using UnityEngine.InputSystem;

//[DefaultExecutionOrder(-1)]
public class PlayerControler : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Camera playerCamera;

    private InputListener inputListener;


    [Header("Base movement")]
    public float runAcceleration = 50f;
    public float runSpeed = 4f;
    public float drag = 0.1f;

    [Header("Camera Settings")]
    public float lookSensitivityH = 0.1f;
    public float lookSensitivityV = 0.1f;
    public float lookLimitV = 89f;

    private Vector2 cameraRotation = Vector2.zero;
    private Vector2 playerTargetRotation = Vector2.zero;


    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        inputListener = GetComponent<InputListener>();
    }

    private void FixedUpdate()
    {
        Locomotion();
    }

    private void LateUpdate()
    {
        Look();
    }

    public void Locomotion()
    {
        //Move towards camera direction
        Vector3 movementDirection = transform.right * inputListener.movementInput.x + transform.forward * inputListener.movementInput.y;
        Vector3 movementDelta = movementDirection * runAcceleration * Time.deltaTime;
        Vector3 newVelocity = characterController.velocity + movementDelta;

        //Add drag to player
        Vector3 currentDrag = newVelocity.normalized * drag * Time.deltaTime;
        newVelocity = (newVelocity.magnitude > drag * Time.deltaTime) ? newVelocity - currentDrag : Vector3.zero;
        //Clamp to max speed
        newVelocity = Vector3.ClampMagnitude(newVelocity, runSpeed);
        //move once per frame
        characterController.Move(newVelocity * Time.deltaTime);
    }


    public void Look()
    {
        Ray ray = playerCamera.ScreenPointToRay(inputListener.lookInput);

        // Raycast to find where mouse is pointing (use a plane at player's Y level)
        Plane groundPlane = new Plane(Vector3.up, transform.position);
        // Draw plane visualization
        float planeSize = 50f;
        Vector3 planeCenter = transform.position;
        Debug.DrawLine(planeCenter - Vector3.right * planeSize, planeCenter + Vector3.right * planeSize, Color.red);
        Debug.DrawLine(planeCenter - Vector3.forward * planeSize, planeCenter + Vector3.forward * planeSize, Color.blue);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 targetPoint = ray.origin + ray.direction * distance;
            Vector3 directionToMouse = (targetPoint - transform.position).normalized;

            // Calculate angle and rotate character
            float angle = Mathf.Atan2(directionToMouse.x, directionToMouse.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
        }
    }



}


using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Locomotion2 : MonoBehaviour
{
    [Header("Components")]
    [SerializeField] private CharacterController characterController;
    [SerializeField] private Camera playerCamera;

    private InputListener2 inputListener2;

    [Header("Base movement")]
    public float runAcceleration = 50f;
    public float runSpeed = 4f;
    public float drag = 0.1f;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        inputListener2 = GetComponent<InputListener2>();
    }

    private void FixedUpdate()
    {
        Locomotion();
    }
    void LateUpdate()
    {
        Look();
    }

    public void Locomotion()
    {
        //Move towards camera ray
        Vector3 movementDirection = transform.right * inputListener2.movementInput.x + transform.forward * inputListener2.movementInput.y;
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
        //Raycast to find where mouse is pointing
        Ray ray = playerCamera.ScreenPointToRay(inputListener2.lookInput);
        Plane groundPlane = new Plane(Vector3.up, transform.position);
        //Draw plane
        float planeSize = 50f;
        Vector3 planeCenter = transform.position;

        Debug.DrawLine(planeCenter - Vector3.right * planeSize, planeCenter + Vector3.right * planeSize, Color.red);
        Debug.DrawLine(planeCenter - Vector3.forward * planeSize, planeCenter + Vector3.forward * planeSize, Color.red);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 targetPoint = ray.origin + ray.direction * distance;
            Vector3 directionToMouse = (targetPoint - transform.position).normalized;

            //Calculate angle and rotation

            float angle = Mathf.Atan2(directionToMouse.x, directionToMouse.z) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(0f, angle, 0f);



        }
    }

}

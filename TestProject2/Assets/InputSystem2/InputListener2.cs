using UnityEngine;
using UnityEngine.InputSystem;

public class InputListener2 : MonoBehaviour
{

    public InputMap inputMap;
    public Vector2 movementInput;
    public Vector2 lookInput;
    public bool isShooting;

    public void OnMovement(InputValue moventValue)
    {
        movementInput = moventValue.Get<Vector2>();
        //Debug.Log("Movement Input: " + movementInput);
    }

    public void OnLook(InputValue lookValue)
    {
        lookInput = lookValue.Get<Vector2>();
        //Debug.Log("Look Input: " + lookInput);
    }
}

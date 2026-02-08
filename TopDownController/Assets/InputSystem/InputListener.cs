using UnityEngine;
using UnityEngine.InputSystem;

public class InputListener : MonoBehaviour
{
    public InputMap inputMap;
    public Vector2 movementInput;
    public Vector2 lookInput;
    public bool isShooting;

    public Shooting shootingScript;



    private void OnEnable()
    {
        // inputMap = new InputMap();
        // inputMap.Enable();
        // inputMap.OnFoot.Enable();
        //inputMap.OnFoot.SetCallbacks(this);
    }

    private void OnDisable()
    {
        //inputMap.OnFoot.Disable();
        //inputMap.OnFoot.RemoveCallbacks(this);
    }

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

    // public void OnShoot(InputValue shootValue)
    // {
    //     isShooting = shootValue.isPressed;
    //     if (isShooting)
    //     {
    //         Debug.Log("Shoot!");
    //     }
    // }

    public void OnShoot(InputValue ctx)
    {
        //isShooting = ctx.ReadValueAsButton();

        shootingScript.Shoot();

        // isShooting = ctx.Get<float>() > 0.5f;
        // Debug.Log("Shoot Input: " + isShooting);
    }
}

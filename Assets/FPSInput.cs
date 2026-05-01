using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[AddComponentMenu("Control/FPS-Input")]
public class FPSInput : MonoBehaviour
{
    public InputAction moveAction;

    public float speed = 2f;

    public float gravity = -9.8f;

    private CharacterController charController;


    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        charController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        var deltaVector = moveAction.ReadValue<Vector2>();
        var moveVector = new Vector3(deltaVector.x, 0, deltaVector.y); 
        moveVector = Vector3.ClampMagnitude(moveVector, speed);

        moveVector.y = gravity;

        moveVector *= Time.deltaTime * speed;
        moveVector = transform.TransformDirection(moveVector);

        charController.Move(moveVector);
    }
}

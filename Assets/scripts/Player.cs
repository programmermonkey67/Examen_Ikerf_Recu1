using UnityEngine;
using UnityEngine.InputSystem;
public class Player : MonoBehaviour
{
    public Rigidbody2D rBody2D;	
    private InputAction moveAction;    

    public Vector2 moveDirection;   	  

    public float movementSpeed = 5f;    

    void Awake()
    {
    rBody2D = GetComponent<Rigidbody2D>();
    moveAction = InputSystem.actions["Move"]; 
    
    } 

    void FixedUpdate()
    {
    moveDirection = moveAction.ReadValue<Vector2>();
    rBody2D.linearVelocity = new Vector2 (moveDirection.x * movementSpeed, rBody2D.linearVelocity.y);
    }
}

using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f; // Speed of the player movement
    public float jumpForce = 5f; // Force applied when the player jumps
    private Rigidbody playerRb; // Reference to the player's Rigidbody component
    bool isGrounded;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       playerRb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        GetMovementInput();
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            Jump();
        }
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);
    }

    public void Move(Vector3 direction)
    {
        // Move the player in the specified direction
        transform.Translate(direction * moveSpeed * Time.deltaTime);
    }

    public void Jump()
    {
        // Apply an upward force to the player's Rigidbody to make it jump
        playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        
    }

    private void GetMovementInput()
    {
        // Get input from the player for movement
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        // Create a movement direction vector based on the input
        Vector3 movementDirection = new Vector3(horizontalInput, 0f, verticalInput).normalized;
        // Move the player in the specified direction
        Move(movementDirection);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.2f, 0.8f); /// Set the color of the gizmo to orange
        Gizmos.DrawLine(transform.position, transform.forward * 500f); /// Draw a line from the player's position in the forward direction for 500 units
    }
}

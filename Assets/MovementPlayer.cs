using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController Controller;
    public Transform CameraPoint;
    public float WalkSpeed = 4f;
    public float RunSpeed = 7f;
    public float CrouchSpeed = 2f;
    public float JumpHeight = 1.5f;
    public float Gravity = -20f;
    public float StandingHeight = 2f;
    public float CrouchingHeight = 1f;
    public float StandingCameraHeight = 1.6f;
    public float CrouchingCameraHeight = 0.9f;
    
    private float verticalSpeed;
    private bool isCrouching;

    private void Update()
    {
        ChangeCrouch();
        MovePlayer();
        ApplyGravityAndJump();
    }

    private void MovePlayer()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 direction = transform.right * horizontal + transform.forward * vertical;

        if (direction.magnitude > 1f)
        {
            direction.Normalize();
        }

        float speed = WalkSpeed;

        if (Input.GetKey (KeyCode.LeftShift) && !isCrouching)
        {
            speed = RunSpeed;
        }

        if (isCrouching)
        {
            speed = CrouchSpeed;
        }
        
        Controller.Move(direction * speed * Time.deltaTime);
    }

    private void ApplyGravityAndJump()
    {
        if (Controller.isGrounded && verticalSpeed < 0f)
        {
            verticalSpeed = -2f;
        }
        if (Controller.isGrounded && Input.GetKeyDown(KeyCode.Space) && !isCrouching)
        {
            verticalSpeed = Mathf.Sqrt(JumpHeight * -2f * Gravity);
        }

        verticalSpeed += Gravity * Time.deltaTime;
        Controller.Move(Vector3.up * verticalSpeed * Time.deltaTime);
    }

    private void ChangeCrouch()
    {
        if (!Input.GetKeyDown(KeyCode.C))
        {
            return;
        }

        isCrouching = !isCrouching;
        Controller.height = isCrouching ? CrouchingHeight : StandingHeight;
        Controller.center = Vector3.up * Controller.height * 0.5f;

        float cameraHeight = isCrouching ? CrouchingCameraHeight : StandingCameraHeight;

        CameraPoint.localPosition = Vector3.up * cameraHeight; 
    }
}

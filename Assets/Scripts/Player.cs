using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float playerSpeed;
    private Rigidbody2D rb;
    private Vector2 playerDirection;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        float directionY = 0f;

        // Keyboard (W/S or Up/Down)
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) directionY += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) directionY -= 1f;
        }

        // Gamepad left stick / dpad
        if (Gamepad.current != null)
        {
            directionY += Gamepad.current.leftStick.ReadValue().y;
            // include dpad if needed:
            directionY += Gamepad.current.dpad.ReadValue().y;
        }

        // Clamp and normalize to mimic GetAxisRaw behavior
        directionY = Mathf.Clamp(directionY, -1f, 1f);
        playerDirection = new Vector2(0f, directionY).normalized;
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(0f, playerDirection.y * playerSpeed);
    }
}
using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    private const KeyCode LeftMouse = KeyCode.Mouse0;
    private const KeyCode RightMouse = KeyCode.Mouse1;

    public event Action LeftMouseClicked;
    public event Action RightMouseClicked;

    private void Update()
    {
        if (Input.GetKeyDown(LeftMouse))
            LeftMouseClicked?.Invoke();

        if (Input.GetKeyDown(RightMouse))
            RightMouseClicked?.Invoke();
    }
}
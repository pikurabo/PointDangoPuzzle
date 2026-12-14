using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class Input : MonoBehaviour
{
    public event Action<int> OnHorizontalInput;

    public void OnHorizontal(InputValue value)
    {
        if (OnHorizontalInput == null) return;

        OnHorizontalInput?.Invoke(value.Get<float>() == 0f ? 0 : (int)Mathf.Sign(value.Get<float>()));
    }
}

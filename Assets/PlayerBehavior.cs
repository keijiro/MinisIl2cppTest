using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PlayerBehavior : MonoBehaviour
{
    public void OnLeft(InputAction.CallbackContext context)
      => transform.Rotate(Vector3.up, -5f);

    public void OnRight(InputAction.CallbackContext context)
      => transform.Rotate(Vector3.up, 5f);
}

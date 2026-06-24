public class InputService : IInputService
{
    public bool IsJumpPressed()
    {
        return UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.Space);
    }

    public float GetHorizontalAxis()
    {
        return UnityEngine.Input.GetAxis("Horizontal");
    }
}
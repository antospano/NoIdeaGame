using UnityEngine;

public class HideCursor : MonoBehaviour
{
    public void HideInGameCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}

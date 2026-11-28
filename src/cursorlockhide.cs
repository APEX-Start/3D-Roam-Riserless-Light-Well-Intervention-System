using UnityEngine;

/// <summary>
/// 鼠标指针锁定控制。
///
/// 进入场景时锁定指针；按住左 Alt 键释放指针，松开后重新锁定。
/// </summary>
public class cursorlockhide : MonoBehaviour
{
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftAlt))
        {
            Cursor.lockState = CursorLockMode.None;
        }
        else if (Input.GetKeyUp(KeyCode.LeftAlt))
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}

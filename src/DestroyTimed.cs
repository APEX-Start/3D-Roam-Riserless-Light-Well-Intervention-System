using UnityEngine;

/// <summary>
/// 延时销毁物体：启动后经过 <see cref="time"/> 秒销毁自身 GameObject。
/// </summary>
public class DestroyTimed : MonoBehaviour
{
    /// <summary>延迟秒数（默认 5）。</summary>
    public float time = 5f;

    private void Start()
    {
        Destroy(gameObject, time);
    }
}

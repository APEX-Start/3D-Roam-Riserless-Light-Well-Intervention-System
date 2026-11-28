using UnityEngine;

/// <summary>
/// 动画播放控制。
///
/// 通过 Animator 的 "speed" 浮点参数控制动画播放状态：
///   J → speed =  1（正放）
///   K → speed = -1（倒放）
///   L → speed =  0（暂停）
/// </summary>
public class AnimationPlayControl : MonoBehaviour
{
    /// <summary>被控制的 Animator。</summary>
    public Animator ani;

    private void Start()
    {
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            ani.SetFloat("speed", 0f);
        }

        if (Input.GetKeyDown(KeyCode.K))
        {
            ani.SetFloat("speed", -1f);
        }

        if (Input.GetKeyDown(KeyCode.J))
        {
            ani.SetFloat("speed", 1f);
        }
    }
}

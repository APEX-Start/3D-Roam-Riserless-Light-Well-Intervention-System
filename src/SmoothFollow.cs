using UnityEngine;

/// <summary>
/// 平滑跟随相机。
///
/// 以 <see cref="target"/> 为参考点，按 distance / height 计算期望位置，
/// 使用 Lerp 做位置阻尼、Slerp 做朝向阻尼；关闭平滑时直接 LookAt。
/// Update 中按 ESC 退出程序。
/// </summary>
public class SmoothFollow : MonoBehaviour
{
    /// <summary>跟随目标。</summary>
    public Transform target;

    /// <summary>相机在目标后方的距离（默认 3）。</summary>
    public float distance = 3f;

    /// <summary>相机相对目标的高度（默认 3）。</summary>
    public float height = 3f;

    /// <summary>位置阻尼系数（默认 5）。</summary>
    public float damping = 5f;

    /// <summary>是否启用平滑旋转（默认开启）。</summary>
    public bool smoothRotation = true;

    /// <summary>旋转阻尼系数（默认 10）。</summary>
    public float rotationDamping = 10f;

    private void FixedUpdate()
    {
        // 期望位置：目标局部空间中的 (0, height, -distance)
        Vector3 desiredPosition = target.TransformPoint(0f, height, -distance);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * damping);

        if (smoothRotation)
        {
            Quaternion desiredRotation = Quaternion.LookRotation(target.position - transform.position, target.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, Time.deltaTime * rotationDamping);
        }
        else
        {
            transform.LookAt(target, target.up);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }
}

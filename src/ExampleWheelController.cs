using UnityEngine;

/// <summary>
/// 车轮（绞车滚筒）控制器。
///
/// ↑ 键施加负向相对扭矩，↓ 键施加正向相对扭矩；
/// 同时把角速度换算后写入材质属性 "_MotionAmount"，用于驱动运动模糊。
/// </summary>
public class ExampleWheelController : MonoBehaviour
{
    /// <summary>扭矩加速度。</summary>
    public float acceleration;

    /// <summary>用于接收运动模糊参数的渲染器（可为 null）。</summary>
    public Renderer motionVectorRenderer;

    private Rigidbody m_Rigidbody;

    private void Start()
    {
        m_Rigidbody = GetComponent<Rigidbody>();
        m_Rigidbody.maxAngularVelocity = 100f;
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            m_Rigidbody.AddRelativeTorque(new Vector3(-1f * acceleration, 0f, 0f), ForceMode.Acceleration);
        }
        else if (Input.GetKey(KeyCode.DownArrow))
        {
            m_Rigidbody.AddRelativeTorque(new Vector3(1f * acceleration, 0f, 0f), ForceMode.Acceleration);
        }

        float wheelAngularVelocity = -m_Rigidbody.angularVelocity.x / 100f;

        if (motionVectorRenderer)
        {
            motionVectorRenderer.material.SetFloat(Uniforms._MotionAmount, Mathf.Clamp(wheelAngularVelocity, -0.25f, 0.25f));
        }
    }

    private static class Uniforms
    {
        internal static readonly int _MotionAmount = Shader.PropertyToID("_MotionAmount");
    }
}

using UnityEngine;

/// <summary>
/// 全景第一人称漫游相机控制器。
///
/// 行为要点（均与原始构建的 IL 逐条对应）：
///   · 水平移动使用 Unity Input Manager 的 "Horizontal" / "Vertical" 轴；
///     前进方向取自 <see cref="Transform.GetChild"/> 0 号子物体的 forward。
///   · 相机被硬钳制在 Min_x/Max_x、Min_y/Max_y、Min_z/Max_z 构成的包围盒内。
///   · E / Q 沿世界 Y 轴升 / 降（速度 = 帧间隔 × <see cref="sleeps"/>），到达 Min_y / Max_y 时被钳制住。
///   · 视角旋转必须按住鼠标中键（GetMouseButton(1)）才会生效；
///     偏航（yaw）作用于本物体，俯仰（pitch）作用于 <see cref="HeadObj"/>。
/// </summary>
public class QuanJingCamera : MonoBehaviour
{
    /// <summary>移动与转动的速度系数（原始命名如此）。</summary>
    public float sleeps;

    /// <summary>头部节点，负责俯仰旋转。</summary>
    public Transform HeadObj;

    /// <summary>水平包围盒 X 下限。</summary>
    public float Min_x;

    /// <summary>水平包围盒 X 上限。</summary>
    public float Max_x;

    /// <summary>水平包围盒 Z 下限。</summary>
    public float Min_z;

    /// <summary>水平包围盒 Z 上限。</summary>
    public float Max_z;

    /// <summary>垂直范围下限。</summary>
    public float Min_y;

    /// <summary>垂直范围上限。</summary>
    public float Max_y;

    private void Start()
    {
    }

    private void Update()
    {
        // 先读取两个输入轴，再计算位移量（与原始构建的求值顺序一致）
        float axisHorizontal = Input.GetAxis("Horizontal");
        float axisVertical = Input.GetAxis("Vertical");

        // 水平 / 垂直位移量：输入轴 × 帧间隔 × 速度系数
        float horizontal = axisHorizontal * Time.deltaTime * sleeps;
        float vertical = axisVertical * Time.deltaTime * sleeps;

        // 只有当相机位于水平包围盒内时才允许移动
        if (transform.position.x <= Max_x && transform.position.x >= Min_x &&
            transform.position.z <= Max_z && transform.position.z >= Min_z)
        {
            Vector3 forward = transform.GetChild(0).forward;
            transform.Translate(forward * vertical, Space.World);

            Vector3 right = transform.right;
            transform.Translate(right * horizontal, Space.World);
        }

        // X 轴限位
        if (transform.position.x >= Max_x)
        {
            transform.position = new Vector3(Max_x, transform.position.y, transform.position.z);
        }

        if (transform.position.x <= Min_x)
        {
            transform.position = new Vector3(Min_x, transform.position.y, transform.position.z);
        }

        // Z 轴限位
        if (transform.position.z <= Min_z)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, Min_z);
        }

        if (transform.position.z >= Max_z)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, Max_z);
        }

        // Y 轴上限：未触顶时才响应 E（沿世界 Y 轴上升，x/z 保持为 0）
        if (transform.position.y < Max_y)
        {
            if (Input.GetKey(KeyCode.E))
            {
                transform.Translate(0f, Time.deltaTime * sleeps, 0f, Space.World);
            }
        }
        else
        {
            transform.position = new Vector3(transform.position.x, Max_y, transform.position.z);
        }

        // Y 轴下限：未触底时才响应 Q
        if (transform.position.y > Min_y)
        {
            if (Input.GetKey(KeyCode.Q))
            {
                // 原始构建中此处调用的是三参数重载 Translate(x, y, z)，默认即世界空间；
                // E 分支调用的是带 Space.World 的四参数重载。两者行为一致，此处如实还原。
                transform.Translate(0f, Time.deltaTime * -sleeps, 0f);
            }
        }
        else
        {
            transform.position = new Vector3(transform.position.x, Min_y, transform.position.z);
        }

        // 视角旋转：必须按住鼠标中键
        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X") * sleeps / 10f;
            float mouseY = Input.GetAxis("Mouse Y") * sleeps / 10f;

            Quaternion yaw = transform.localRotation * Quaternion.Euler(0f, mouseX, 0f);
            Quaternion pitch = HeadObj.transform.localRotation * Quaternion.Euler(-mouseY, 0f, 0f);

            transform.localRotation = Quaternion.Lerp(transform.localRotation, yaw, 1f);
            HeadObj.transform.localRotation = Quaternion.Lerp(HeadObj.transform.localRotation, pitch, 1f);
        }
    }
}

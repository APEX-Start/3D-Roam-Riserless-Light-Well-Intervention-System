using Cinemachine;
using UnityEngine;

/// <summary>
/// Cinemachine 虚拟相机循环切换器。
///
/// 按 B 键在 virtualCameras 数组中循环切换当前激活的虚拟相机。
/// </summary>
public class CameraSwitcher : MonoBehaviour
{
    /// <summary>参与切换的 Cinemachine 虚拟相机列表。</summary>
    public CinemachineVirtualCamera[] virtualCameras;

    /// <summary>当前激活的相机下标。</summary>
    private int currentCameraIndex;

    private void Start()
    {
        SetActiveCamera(currentCameraIndex, true);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            SwitchToNextCamera();
        }
    }

    private void SwitchToNextCamera()
    {
        SetActiveCamera(currentCameraIndex, false);
        currentCameraIndex = (currentCameraIndex + 1) % virtualCameras.Length;
        SetActiveCamera(currentCameraIndex, true);
    }

    private void SetActiveCamera(int index, bool isActive)
    {
        if (index >= 0 && index < virtualCameras.Length)
        {
            virtualCameras[index].gameObject.SetActive(isActive);
        }
    }
}

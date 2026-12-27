using UnityEngine;
using Unity.Cinemachine;

// カメラでCinemachineを用いるためのScriptです
// 内部で既にCinemachineを用いています
public class CameraCinemachine
{
    private readonly CinemachineBrain _brain;
    private readonly CameraSetting _setting;
    public CinemachineCamera currentCamera { get; private set; }　// 読み取り専用,代入はこの中でだけ.


    public CameraCinemachine(CameraScript cameraScript, CameraSetting setting) 
    {
        _brain = cameraScript.brain;
        _setting = setting;
        currentCamera = cameraScript.initialCamera;
    }

    // カメラの切り替え処理
    public void SwitchPriority(CinemachineCamera nextCamera)
    {
        if (nextCamera == null || nextCamera == currentCamera) return;
        if (currentCamera == null)
        {
            currentCamera.Priority = _setting.inactivePriority;
        }
        nextCamera.Priority = _setting.activePriority;
        currentCamera = nextCamera;
    }

    // カメラのブレンド
    public void SetBlend(CinemachineBlendDefinition.Styles style, float time)
    {
        if (_brain == null) return;
        _brain.DefaultBlend = new CinemachineBlendDefinition(style, time);
    }

    // カメラの位置調整
    public void SetPosition(Vector2 position)
    {
        if (currentCamera == null) return;
        float currentPositionZ = currentCamera.transform.position.z;
        currentCamera.transform.position = new Vector3(position.x, position.y, currentPositionZ);
    }
}





// 以下は実装用の個人用メモです
// protectedは、abstruct等の継承が多く絡む時に使うべき
// mainCameraにはCinemachineBrainを付けて管理
// CinemachineCameraで、移動先や自分自身のカメラ  (MainCamera,virtualCamera)を扱う
// 今どのカメラかは、Priorityで決められる
// DefaultBlend:CinemachineBlendDefinition.Stylesは、Styles.EaseInOut等がある.

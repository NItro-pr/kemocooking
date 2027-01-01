using UnityEngine;
using Unity.Cinemachine;
using TMPro;


public interface IChangeCamera
{
    ChangeType Type { get;  }
    void ChangeCamera(CinemachineCamera nextCamera);
}


// フェード
public class CameraFadeChange : IChangeCamera
{
    private readonly CameraCinemachine _cinemachine;
    private readonly CameraSetting _setting;
    public ChangeType Type => ChangeType.Fade;
    public CameraFadeChange(CameraCinemachine cinemachine, CameraSetting setting)
    {
        _cinemachine = cinemachine;
        _setting = setting;
    }
    public void ChangeCamera(CinemachineCamera nextCamera)
    {
        if (nextCamera == null) return;

        _cinemachine.SetDefaultBlend(_setting.fadeBlendStyle, _setting.fadeBlendTime);
        _cinemachine.SwitchPriority(nextCamera);
        Debug.Log($"Fadeでカメラを{nextCamera.name}に変更しました");
    }
}


// 即座に変更
public class CameraInstantChange : IChangeCamera
{
    private readonly CameraCinemachine _cinemachine;
    private readonly CameraSetting _setting;
    public ChangeType Type => ChangeType.Instant;
    public CameraInstantChange(CameraCinemachine cinemachine, CameraSetting setting)
    {
        _cinemachine = cinemachine;
        _setting = setting;
    }
    public void ChangeCamera(CinemachineCamera nextCamera)
    {
        if (nextCamera == null) return;

        _cinemachine.SetDefaultBlend(CinemachineBlendDefinition.Styles.Cut, 0f); // Brendなし
        _cinemachine.SwitchPriority(nextCamera);

        Debug.Log($"Instantでカメラを{nextCamera.name}に変更しました");
    }
}




// 以下はメモです
// CinemachineBlendDefinition.Styles:Cut ---
// .EaseInOut ---


// CameraCinemachine で、SetPosition,SetBlend,SetPriorityを実装
// cameraSettingで、 defaultMoveType,defaultChangeType,defaultCameraPosition,\
// defaultCameraZ,activePriority,inactivePriority,linearMoveTime,easingMoveTime,\
// easingCurve,fadeBlendTime,fadeBlendStyle を用意

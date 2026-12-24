using Unity.Cinemachine;
using UnityEngine;

public interface IChangeCamera
{
    void ChangeCamera(CinemachineCamera nextCamera);
}


public class CameraFadeChange : CameraCinemachine, IChangeCamera
{
    //CinemachineBrainの初期化
    public CameraFadeChange(CinemachineBrain brain) : base(brain) { } //base():CameraCinemachineの_brainをそのまま渡しています.
    public void ChangeCamera(CinemachineCamera nextCamera)
    {
        // TODO: フェード暗転 → SwitchPriority(nextCamera) → フェード明転
        SwitchPriority(nextCamera);
        Debug.Log($"Fadeでカメラを{nextCamera.name}に変更しました");
    }
}

public class CameraInstantChange : CameraCinemachine, IChangeCamera
{
    public CameraInstantChange(CinemachineBrain brain) : base(brain) { }
    public void ChangeCamera(CinemachineCamera nextCamera)
    {
        // TODO: カメラを仮想カメラの位置へ移動
        Debug.Log($"Instantでカメラを{nextCamera.name}に変更しました");
    }
}

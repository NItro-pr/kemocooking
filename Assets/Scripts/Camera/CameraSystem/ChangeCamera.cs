using UnityEngine;
using Unity.Cinemachine;


public interface IChangeCamera
{
    void ChangeCamera(CinemachineCamera nextCamera);
}


// フェード
public class CameraFadeChange : CameraCinemachine, IChangeCamera
{
    public CameraFadeChange(CinemachineBrain brain) : base(brain) { }
    public void ChangeCamera(CinemachineCamera nextCamera)
    {
        Debug.Log($"Fadeでカメラを{nextCamera.name}に変更しました");
    }
}


// 即座に変更
public class CameraInstantChange : CameraCinemachine, IChangeCamera
{
    public CameraInstantChange(CinemachineBrain brain) : base(brain) { }
    public void ChangeCamera(CinemachineCamera nextCamera)
    {
        Debug.Log($"Linearでカメラを{nextCamera.name}に変更しました");
    }
}

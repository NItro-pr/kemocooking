using Unity.Cinemachine;
using UnityEngine;


//カメラ移動
public interface IMoveCamera
{
    void MoveCamera(Transform cameraTransform, Vector2 nextPosition, float moveTime);
}

// 1.等速
public class CameraLinearMove : CameraCinemachine, IMoveCamera
{
    public CameraLinearMove(CinemachineBrain brain) : base(brain) { }
    public void MoveCamera(Transform cameraTransform, Vector2 nextPosition, float moveTime)
    {
        
        Debug.Log($"Linearでカメラが{nextPosition}に移動しました");
    }
}

// 2.イージング
public class CameraEasingMove : CameraCinemachine, IMoveCamera
{
    public CameraEasingMove(CinemachineBrain brain) : base(brain) { }
    public void MoveCamera(Transform cameraTransform, Vector2 nextPosition, float moveTime)
    {
        Debug.Log($"Easingでカメラが{nextPosition}に移動しました");
    }
}


// 3.手動(デバッグ用）
public class CameraManualMove : CameraCinemachine, IMoveCamera
{
    public CameraManualMove(CinemachineBrain brain) : base(brain) { }
    public void MoveCamera(Transform cameraTransform, Vector2 nextPosition, float moveTime)
    {
        Debug.Log($"Manualでカメラが{nextPosition}に移動しました");
    }
}

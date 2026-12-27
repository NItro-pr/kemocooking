using UnityEngine;
using Unity.Cinemachine;


// カメラ移動
public interface IMoveCamera
{
    void MoveCamera(Vector2 nextPosition, float moveTime);
}

// 直線移動
public class CameraLinearMove : CameraCinemachine, IMoveCamera
{
    public CameraLinearMove(CinemachineBrain brain) : base(brain) { }
    public void MoveCamera(Vector2 nextPosition, float moveTime)
    {
        Debug.Log($"Linearでカメラが{nextPosition}に移動しました");
    }
}

// イージング
public class CameraEasingMove : CameraCinemachine, IMoveCamera
{
    public CameraEasingMove(CinemachineBrain brain) : base(brain) { }
    public void MoveCamera(Vector2 nextPosition, float moveTime)
    {
        Debug.Log($"Easingでカメラが{nextPosition}に移動しました");
    }
}

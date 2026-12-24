using Unity.Cinemachine;
using UnityEngine;

public class CameraManager
{
    private IMoveCamera _moveCamera;
    private IChangeCamera _changeCamera;

    public void Construct(IMoveCamera moveCamera, IChangeCamera changeCamera)
    {
        _moveCamera = moveCamera;
        _changeCamera = changeCamera;
    }

    //カメラの移動
    public void MoveCamera(Transform cameraTransform, Vector2 nextPosition, float moveTime)
    {
        _moveCamera?.MoveCamera(cameraTransform, nextPosition, moveTime);
    }
    //カメラの変更
    public void ChangeCamera(CinemachineCamera nextCamera)
    {
        _changeCamera?.ChangeCamera(nextCamera);
    }
}

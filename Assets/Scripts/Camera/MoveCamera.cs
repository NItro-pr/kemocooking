using UnityEngine;

public interface IMoveCamera
{
    void MoveCamera(Transform cameraTransform, Vector2 nextPosition, float moveTime);
}

public class CameraLinearMove : IMoveCamera
{
    public void MoveCamera(Transform cameraTransform, Vector2 nextPosition, float moveTime)
    {
        Debug.Log($"Linearでカメラが{nextPosition}に移動しました");
    }
}

public class CameraEasingMove : IMoveCamera
{
    public void MoveCamera(Transform cameraTransform, Vector2 nextPosition, float moveTime)
    {
        Debug.Log($"Easingでカメラが{nextPosition}に移動しました");
    }
}

public class CameraManualMove : IMoveCamera
{
    public void MoveCamera(Transform cameraTransform, Vector2 nextPosition, float moveTime)
    {
        Debug.Log($"Manualでカメラが{nextPosition}に移動しました");
    }
}

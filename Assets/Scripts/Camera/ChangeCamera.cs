using UnityEngine;

public interface IChangeCamera
{
    void ChangeCamera(Camera nextCamera);
}

public class CameraFadeChange : IChangeCamera
{
    public void ChangeCamera(Camera nextCamera)
    {
        Debug.Log($"Fadeでカメラを{nextCamera.name}に変更しました");
    }
}

public class CameraInstantChange : IChangeCamera
{
    public void ChangeCamera(Camera nextCamera)
    {
        Debug.Log($"Instantでカメラを{nextCamera.name}に変更しました");
    }
}

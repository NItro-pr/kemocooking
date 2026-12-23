using UnityEngine;

public class CameraInstaller : MonoBehaviour
{
    [SerializeField] private CameraSetting _cameraSetting;
    [SerializeField] private Camera _defaultCamera;

    private CameraManager _cameraManager; //
    void Awake()
    {
        IMoveCamera moveCamera = _cameraSetting.MoveType switch
        {
            MoveType.Linear => new CameraLinearMove(),
            MoveType.Easing => new CameraEasingMove(),
            MoveType.Manual => new CameraManualMove(),
            _ => new CameraLinearMove()
        };
        IChangeCamera changeCamera = _cameraSetting.ChangeType switch
        {
            ChangeType.Fade => new CameraFadeChange(),
            ChangeType.Instant => new CameraInstantChange(),
            _ => new CameraInstantChange()
        };

        _cameraManager = new CameraManager();
        _cameraManager.Construct(moveCamera, changeCamera);
    }

    void Start()
    {
        _cameraManager.MoveCamera(_defaultCamera.transform, _cameraSetting.defaultCameraPosition,0f);
        _cameraManager.ChangeCamera(_defaultCamera);
    }
}

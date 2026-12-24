using Unity.Cinemachine;
using UnityEngine;

public class CameraInstaller : MonoBehaviour
{
    [SerializeField] private CameraSetting _cameraSetting;
    [SerializeField] private CinemachineBrain _brain;          // Main Cameraをアタッチしてください.
    [SerializeField] private CinemachineCamera _defaultCamera;

    private CameraManager _cameraManager;

    void Awake()
    {
        IMoveCamera moveCamera = _cameraSetting.MoveType switch
        {
            MoveType.Linear => new CameraLinearMove(_brain),
            MoveType.Easing => new CameraEasingMove(_brain),
            MoveType.Manual => new CameraManualMove(_brain),
            _ => new CameraLinearMove(_brain)
        };
        IChangeCamera changeCamera = _cameraSetting.ChangeType switch
        {
            ChangeType.Fade => new CameraFadeChange(_brain),
            ChangeType.Instant => new CameraInstantChange(_brain),
            _ => new CameraInstantChange(_brain)
        };

        _cameraManager = new CameraManager();
        _cameraManager.Construct(moveCamera, changeCamera);
    }

    void Start()
    {
        _cameraManager.MoveCamera(_defaultCamera.transform, _cameraSetting.defaultCameraPosition, 0f);
        _cameraManager.ChangeCamera(_defaultCamera);
    }
}

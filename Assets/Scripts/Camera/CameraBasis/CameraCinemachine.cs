using Unity.Cinemachine;
using UnityEngine;


public abstract class CameraCinemachine
{
    protected readonly CinemachineBrain _brain;
    protected CinemachineCamera _currentCamera;

    protected CameraCinemachine(CinemachineBrain brain)
    {
        _brain = brain;
    }

    protected void SwitchPriority(CinemachineCamera nextCamera)
    {
        if (_currentCamera != null)
        {
            _currentCamera.Priority = 0;
        }

        nextCamera.Priority = 10;
        _currentCamera = nextCamera;
    }
}

using UnityEngine;
using VContainer;
using VContainer.Unity;

public class CameraTestLifetimeScope : LifetimeScope
{
    [SerializeField] private CameraInstaller _cameraInstaller;

    protected override void Configure(IContainerBuilder builder)
    {
        if (_cameraInstaller == null)
        {
            throw new MissingReferenceException("CameraTestLifetimeScope に CameraInstaller を設定してください。");
        }

        _cameraInstaller.Install(builder);
    }

}

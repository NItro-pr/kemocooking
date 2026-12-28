using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class CameraInstaller : MonoBehaviour
{
    [SerializeField] private CameraSetting _setting;
    [SerializeField] private CameraScript _cameraScript;

    public void Install(IContainerBuilder builder)
    {
        builder.RegisterInstance(_setting);
        builder.RegisterComponent(_cameraScript);

        builder.Register<CameraCinemachine>(Lifetime.Singleton);

        builder.Register<IChangeCamera, CameraFadeChange>(Lifetime.Singleton);
        builder.Register<IChangeCamera, CameraInstantChange>(Lifetime.Singleton);
        builder.Register<IMoveCamera, CameraLinearMove>(Lifetime.Singleton);
        builder.Register<IMoveCamera, CameraEasingMove>(Lifetime.Singleton);

        builder.Register<CameraManager>(Lifetime.Singleton)
            .AsSelf()
            .As<ICameraChanger>()
            .As<ICameraMover>();

        builder.RegisterBuildCallback(resolver =>
        {
            var rootObjects = gameObject.scene.GetRootGameObjects();
            var changers = new List<CameraTapToChange>();
            var movers = new List<CameraTapToMove>();

            foreach (var root in rootObjects)
            {
                root.GetComponentsInChildren(true, changers);
                foreach (var target in changers)
                {
                    resolver.Inject(target);
                }

                root.GetComponentsInChildren(true, movers);
                foreach (var target in movers)
                {
                    resolver.Inject(target);
                }
            }
        });
    }
}

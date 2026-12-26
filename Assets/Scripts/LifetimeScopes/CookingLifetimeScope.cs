using UnityEngine;
using VContainer;
using VContainer.Unity;

public class CookingLifetimeScope : LifetimeScope
{
    [SerializeField] private FoodData carrot;

    protected override void Configure(IContainerBuilder builder)
    {
        //調理処理
        builder.Register<CookingService>(Lifetime.Scoped);

        //ViewModel
        builder.Register<CookingViewModel>(Lifetime.Scoped);

        //View
        builder.RegisterComponentInHierarchy<FoodView>();
        builder.RegisterComponentInHierarchy<CookingToolView>();

        //食材の初期化
        builder.RegisterBuildCallback(container =>
        {
            var viewModel = container.Resolve<CookingViewModel>();
            viewModel.Initialize(carrot);
        });
    }
}

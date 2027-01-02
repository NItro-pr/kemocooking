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

        //ViewModel, 食材ごとに新しく生成
        builder.Register<FoodViewModel>(Lifetime.Transient);

    }
}

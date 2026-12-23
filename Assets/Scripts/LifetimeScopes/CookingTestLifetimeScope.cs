using UnityEngine;
using VContainer;
using VContainer.Unity;

public sealed class CookingTestLifetimeScope : LifetimeScope
{
    [SerializeField] private FoodData carrot;
    [SerializeField] private FoodData beef;
    [SerializeField] private FoodData egg;

    protected override void Configure(IContainerBuilder builder)
    {
        if (carrot == null || beef == null || egg == null)
            throw new MissingReferenceException("調理テスト用のにんじん、牛肉、卵を設定してください。");

        builder.Register<CookingService>(Lifetime.Scoped);
        builder.RegisterEntryPoint<CookingTestEntryPoint>(Lifetime.Scoped)
            .WithParameter(nameof(carrot), carrot)
            .WithParameter(nameof(beef), beef)
            .WithParameter(nameof(egg), egg);
    }
}

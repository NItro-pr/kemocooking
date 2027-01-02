using VContainer;
using VContainer.Unity;

public class CookingLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        //調理処理
        builder.Register<CookingService>(Lifetime.Scoped);

        // 食材と器具ごとに独立した状態を持たせる。
        builder.Register<FoodViewModel>(Lifetime.Transient);

        // 調理器具によって異なる CookingMethod を渡す
        builder.RegisterFactory<CookingMethod, CookingContainerViewModel>(
            resolver =>
            {
                var cooking = resolver.Resolve<CookingService>();
                return method => new CookingContainerViewModel(cooking, method);
            }, Lifetime.Scoped);
    }
}

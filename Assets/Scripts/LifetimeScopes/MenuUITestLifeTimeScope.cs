using VContainer;
using VContainer.Unity;

public class MenuUITestLifeTimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        //ViewModelを登録
        builder.Register<MenuViewModel>(Lifetime.Scoped);
        builder.Register<SettingsViewModel>(Lifetime.Scoped);

        //シーン上のViewを登録
        builder.RegisterComponentInHierarchy<MenuView>();
        builder.RegisterComponentInHierarchy<SettingsView>();

        //入力処理を登録
        builder.RegisterEntryPoint<MenuUITestEntryPoint>(Lifetime.Scoped);
    }
}

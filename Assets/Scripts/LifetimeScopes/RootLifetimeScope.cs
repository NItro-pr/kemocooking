using VContainer;
using VContainer.Unity;

/// <summary>
/// ゲーム全体で共有するインスタンスを管理する
/// </summary>
public sealed class RootLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        // ゲーム設定
        builder.Register<GameSettings>(Lifetime.Singleton);
    }
}

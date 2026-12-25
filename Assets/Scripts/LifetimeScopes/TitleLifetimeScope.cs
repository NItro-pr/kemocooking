using VContainer;
using VContainer.Unity;

public class TitleLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        // シーン遷移
        builder.Register<SceneTransitionService>(
            Lifetime.Scoped);

        // ViewModel
        builder.Register<TitleViewModel>(
            Lifetime.Scoped);

        // View
        builder.RegisterComponentInHierarchy<TitleView>();
    }
}

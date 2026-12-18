using VContainer;
using VContainer.Unity;

public class TextUITestLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        // ViewModelを登録
        builder.Register<DialogueViewModel>(Lifetime.Scoped);

        // シーン上のViewを登録
        builder.RegisterComponentInHierarchy<TextUIView>();

        // ゲーム開始時の処理を登録
        builder.RegisterEntryPoint<DialogueTestEntryPoint>(
            Lifetime.Scoped);
    }
}

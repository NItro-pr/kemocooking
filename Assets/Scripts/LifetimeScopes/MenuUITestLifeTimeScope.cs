using UnityEngine;
using VContainer;
using VContainer.Unity;

public class MenuUITestLifeTimeScope : LifetimeScope
{
    [SerializeField] private DialogueData dialogueData;

    protected override void Configure(IContainerBuilder builder)
    {
        if (dialogueData == null)
            throw new MissingReferenceException(
                "Dialogue Dataを設定してください。");

        // 停止処理を登録
        builder.Register<PauseService>(Lifetime.Scoped);

        // 会話UI
        builder.RegisterInstance(dialogueData);

        builder.Register<DialogueViewModel>(Lifetime.Scoped);

        builder.RegisterComponentInHierarchy<TextUIView>();

        builder.RegisterEntryPoint<DialogueTestEntryPoint>(Lifetime.Scoped);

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

using UnityEngine;
using VContainer;
using VContainer.Unity;

public class TextUITestLifetimeScope : LifetimeScope
{
    [SerializeField] private DialogueData dialogueData;

    protected override void Configure(IContainerBuilder builder)
    {
        if (dialogueData == null)
            throw new MissingReferenceException("TextUITestLifetimeScope に Dialogue Data を設定してください。");

        builder.RegisterInstance(dialogueData);

        // テストシーンを単独で起動する場合も設定を読み込む。
        if (!builder.Exists(typeof(GameSettings), findParentScopes: true))
            builder.Register<GameSettings>(Lifetime.Scoped);

        // ViewModelを登録
        builder.Register<DialogueViewModel>(Lifetime.Scoped);

        // シーン上のViewを登録
        builder.RegisterComponentInHierarchy<TextUIView>();

        // ゲーム開始時の処理を登録
        builder.RegisterEntryPoint<DialogueTestEntryPoint>(
            Lifetime.Scoped);
    }
}

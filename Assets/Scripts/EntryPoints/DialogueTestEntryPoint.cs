using VContainer.Unity;

public sealed class DialogueTestEntryPoint : IStartable
{
    private readonly DialogueViewModel viewModel;

    public DialogueTestEntryPoint(DialogueViewModel viewModel)
    {
        this.viewModel = viewModel;
    }

    public void Start()
    {
        viewModel.Show(
            new DialogueLine
            {
                speaker = "nora",
                body = "セリフのテストだよ！"
            },
            new DialogueLine
            {
                speaker = "nora",
                body = "UIをクリックすると次のセリフが出てくるよ！"
            },
            new DialogueLine
            {
                speaker = "nora",
                body = "リッチテキストも使えるよ！途中で文字を大きくできるよ！！！<size=150%>デカい！</size>"
            }
        );
    }
}

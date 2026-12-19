using VContainer.Unity;

/// <summary>
/// 会話の開始処理を行う
/// </summary>
public sealed class DialogueTestEntryPoint : IStartable
{
    private readonly DialogueViewModel viewModel;
    private readonly DialogueData dialogueData;

    public DialogueTestEntryPoint(DialogueViewModel viewModel, DialogueData dialogueData)
    {
        this.viewModel = viewModel;
        this.dialogueData = dialogueData;
    }

    public void Start()
    {
        viewModel.Show(dialogueData.Lines);
    }
}

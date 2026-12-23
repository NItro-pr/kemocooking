using System;
using R3;

public sealed class DialogueViewModel : IDisposable
{
    //ReactivePropertyを使用して現在表示しているセリフを管理
    //Currentがnullの場合は、会話ウィンドウを閉じている状態とする
    private readonly ReactiveProperty<DialogueLine?> current = new(null);

    private DialogueLine[] lines = Array.Empty<DialogueLine>();
    private int index;

    public ReadOnlyReactiveProperty<DialogueLine?> Current => current;

    public void Show(params DialogueLine[] dialogue)
    {
        lines = dialogue ?? Array.Empty<DialogueLine>();
        index = 0;

        current.Value = lines.Length > 0 ? lines[0] : null;
    }

    public void Next()
    {
        if (index >= lines.Length) return;

        index++;

        if (index < lines.Length)
        {
            current.Value = lines[index];
            return;
        }

        lines = Array.Empty<DialogueLine>();
        current.Value = null;
    }

    public void Dispose() => current.Dispose();
}

using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public sealed class TextUIView : MonoBehaviour
{
    [SerializeField] private Button window;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text bodyText;

    private float charactersPerSecond;
    private int characterCount;
    private double revealedCharacters;

    private bool IsRevealing => characterCount > 0 && bodyText.maxVisibleCharacters < characterCount;

    [Inject]
    public void Construct(DialogueViewModel viewModel, GameSettings settings)
    {
        settings.TextSpeed
            .Subscribe(speed => charactersPerSecond = speed)
            .AddTo(this);

        window.OnClickAsObservable()
            .Subscribe(_ =>
            {
                if (IsRevealing)
                    bodyText.maxVisibleCharacters = characterCount;
                else
                    viewModel.Next();
            })
            .AddTo(this);

        viewModel.Current
            .Subscribe(Render)
            .AddTo(this);
    }

    private void Update()
    {
        if (!IsRevealing) return;

        // 速度変更が表示済みの文字に影響しないよう、フレームごとに加算する。
        revealedCharacters += Time.unscaledDeltaTime * charactersPerSecond;
        bodyText.maxVisibleCharacters = Mathf.Min((int)revealedCharacters, characterCount);
    }

    private void Render(DialogueLine? line)
    {
        characterCount = 0;
        window.gameObject.SetActive(line != null);

        if (line == null) return;

        speakerText.text = line.speaker ?? string.Empty;
        bodyText.text = line.body ?? string.Empty;

        // リッチテキストのタグを除いた文字数を使い、改行位置は全文のまま保つ。
        bodyText.maxVisibleCharacters = int.MaxValue;
        bodyText.ForceMeshUpdate();
        characterCount = bodyText.textInfo.characterCount;
        revealedCharacters = Mathf.Min(1, characterCount);
        bodyText.maxVisibleCharacters = (int)revealedCharacters;
    }
}

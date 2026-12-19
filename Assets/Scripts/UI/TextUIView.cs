using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public sealed class TextUIView : MonoBehaviour
{
    [SerializeField] private Button window;
    [SerializeField] private Image characterImage;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField, Min(1f)] private float charactersPerSecond = 20f;

    private int characterCount;
    private double revealStartTime;

    private bool IsRevealing => characterCount > 0 && bodyText.maxVisibleCharacters < characterCount;

    [Inject]
    public void Bind(DialogueViewModel viewModel)
    {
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

        var elapsed = Time.unscaledTimeAsDouble - revealStartTime;
        var visible = 1 + (int)(elapsed * charactersPerSecond);
        bodyText.maxVisibleCharacters = Mathf.Min(visible, characterCount);
    }

    private void Render(DialogueLine line)
    {
        characterCount = 0;
        window.gameObject.SetActive(line != null);
        RenderCharacter(line);

        if (line == null) return;

        speakerText.text = line.character != null
            ? line.character.DisplayName
            : line.speaker ?? string.Empty;
        bodyText.text = line.body ?? string.Empty;

        // リッチテキストのタグを除いた文字数を使い、改行位置は全文のまま保つ。
        bodyText.maxVisibleCharacters = int.MaxValue;
        bodyText.ForceMeshUpdate();
        characterCount = bodyText.textInfo.characterCount;
        bodyText.maxVisibleCharacters = Mathf.Min(1, characterCount);
        revealStartTime = Time.unscaledTimeAsDouble;
    }

    private void RenderCharacter(DialogueLine line)
    {
        if (characterImage == null) return;

        var sprite = line?.character != null
            ? line.character.GetSprite(line.expression)
            : null;
        characterImage.sprite = sprite;
        characterImage.enabled = sprite != null;
    }
}

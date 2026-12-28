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
    private float elapsedTime;

    private PauseService pauseService;

    private bool IsRevealing => characterCount > 0 && bodyText.maxVisibleCharacters < characterCount;

    [Inject]
    public void Construct(DialogueViewModel viewModel, GameSettings settings, PauseService pauseService)
    {
        this.pauseService = pauseService;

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

        // 一時停止中は文字送りを止める
        if (pauseService.IsPaused) return;

        elapsedTime += Time.unscaledDeltaTime;

        var visible =
            1 + (int)(elapsedTime * charactersPerSecond);

        bodyText.maxVisibleCharacters =
            Mathf.Min(visible, characterCount);
    }

    private void Render(DialogueLine? line)
    {
        characterCount = 0;
        elapsedTime = 0f;

        window.gameObject.SetActive(line != null);

        if (line == null) return;

        speakerText.text = line.speaker ?? string.Empty;
        bodyText.text = line.body ?? string.Empty;

        bodyText.maxVisibleCharacters = int.MaxValue;
        bodyText.ForceMeshUpdate();

        characterCount = bodyText.textInfo.characterCount;

        bodyText.maxVisibleCharacters =
            Mathf.Min(1, characterCount);
    }
}

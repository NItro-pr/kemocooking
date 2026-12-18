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

    [Inject]
    public void Bind(DialogueViewModel viewModel)
    {
        window.OnClickAsObservable()
            .Subscribe(_ => viewModel.Next())
            .AddTo(this);

        viewModel.Current
            .Subscribe(Render)
            .AddTo(this);
    }

    private void Render(DialogueLine line)
    {
        window.gameObject.SetActive(line != null);

        if (line == null) return;

        speakerText.text = line.speaker ?? string.Empty;
        bodyText.text = line.body ?? string.Empty;
    }
}

using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class TitleView : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button startButton;

    [Header("Error")]
    [SerializeField] private TMP_Text transitionErrorText;

    [Inject]
    public void Construct(TitleViewModel viewModel)
    {
        // はじめからボタン
        startButton.OnClickAsObservable()
            .Subscribe(_ => viewModel.StartGame())
            .AddTo(this);

        // シーン遷移失敗時のメッセージ
        viewModel.TransitionFailed
            .Subscribe(failed =>
                transitionErrorText.gameObject.SetActive(failed))
            .AddTo(this);
    }

    private void Start()
    {
        startButton.Select();
    }
}

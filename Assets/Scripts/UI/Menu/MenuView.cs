using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class MenuView : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject menuRoot;
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject savePanel;
    [SerializeField] private GameObject loadPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject confirmPanel;

    [Header("Buttons")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button loadButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button titleButton;

    [Header("Return To Title")]
    [SerializeField] private Button confirmYesButton;
    [SerializeField] private Button confirmNoButton;
    [SerializeField] private TMP_Text transitionErrorText;

    [Inject]
    public void Construct(MenuViewModel viewModel)
    {
        resumeButton.OnClickAsObservable()
            .Subscribe(_ => viewModel.Close())
            .AddTo(this);

        saveButton.OnClickAsObservable()
            .Subscribe(_ => viewModel.OpenSave())
            .AddTo(this);

        loadButton.OnClickAsObservable()
            .Subscribe(_ => viewModel.OpenLoad())
            .AddTo(this);

        settingsButton.OnClickAsObservable()
            .Subscribe(_ => viewModel.OpenSettings())
            .AddTo(this);

        titleButton.OnClickAsObservable()
            .Subscribe(_ => viewModel.ConfirmReturnToTitle())
            .AddTo(this);

        viewModel.CurrentPage
            .Subscribe(Render)
            .AddTo(this);

        // はい
        confirmYesButton.OnClickAsObservable()
            .Subscribe(_ => viewModel.ReturnToTitle())
            .AddTo(this);

        // いいえ
        confirmNoButton.OnClickAsObservable()
            .Subscribe(_ => viewModel.Back())
            .AddTo(this);

        // シーン遷移エラー
        viewModel.TransitionFailed
            .Subscribe(failed =>
                transitionErrorText.gameObject.SetActive(failed))
            .AddTo(this);
    }

    private void Render(MenuPage page)
    {
        bool fromSettings = settingsPanel.activeSelf;
        bool fromConfirm = confirmPanel.activeSelf;

        menuRoot.SetActive(page != MenuPage.Closed);

        mainPanel.SetActive(page == MenuPage.Main);
        savePanel.SetActive(page == MenuPage.Save);
        loadPanel.SetActive(page == MenuPage.Load);
        settingsPanel.SetActive(page == MenuPage.Settings);
        confirmPanel.SetActive(page == MenuPage.ConfirmReturnToTitle);

        //他の画面から戻ってきたときにボタンを選択する
        if (page == MenuPage.Main)
        {
            if (fromSettings)
                settingsButton.Select();
            else if (fromConfirm)
                titleButton.Select();
            else
                resumeButton.Select();
        }

        //誤操作を防ぐためにデフォルトではタイトルに戻らないを選択する
        if (page == MenuPage.ConfirmReturnToTitle)
        {
            confirmNoButton.Select();
        }
    }
}

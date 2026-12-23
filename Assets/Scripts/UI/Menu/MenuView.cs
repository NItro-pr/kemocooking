using R3;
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
    }

    private void Render(MenuPage page)
    {
        bool fromSettings = settingsPanel.activeSelf;
        menuRoot.SetActive(page != MenuPage.Closed);

        mainPanel.SetActive(page == MenuPage.Main);
        savePanel.SetActive(page == MenuPage.Save);
        loadPanel.SetActive(page == MenuPage.Load);
        settingsPanel.SetActive(page == MenuPage.Settings);
        confirmPanel.SetActive(page == MenuPage.ConfirmReturnToTitle);

        if (page == MenuPage.Main)
            (fromSettings ? settingsButton : resumeButton).Select();
    }
}

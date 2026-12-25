using R3;
using System;

public sealed class MenuViewModel : IDisposable
{
    private readonly SettingsViewModel settings;
    private readonly SceneTransitionService sceneTransition;
    private readonly ReactiveProperty<MenuPage> currentPage = new(MenuPage.Closed);
    private readonly ReactiveProperty<bool> transitionFailed = new(false);

    public MenuViewModel(SettingsViewModel settings, SceneTransitionService sceneTransitionService)
    {
        this.settings = settings;
        this.sceneTransition = sceneTransitionService;

    }

    public ReadOnlyReactiveProperty<MenuPage> CurrentPage => currentPage;
    public ReadOnlyReactiveProperty<bool> TransitionFailed => transitionFailed;

    public bool IsOpen => currentPage.Value != MenuPage.Closed;

    public void Open() => NavigateTo(MenuPage.Main);

    public void Close() => NavigateTo(MenuPage.Closed);

    public void OpenSave() => NavigateTo(MenuPage.Save);

    public void OpenLoad() => NavigateTo(MenuPage.Load);

    public void OpenSettings() => NavigateTo(MenuPage.Settings);

    public void ConfirmReturnToTitle()
        => NavigateTo(MenuPage.ConfirmReturnToTitle);

    /// <summary>
    /// タイトルに戻る処理を実行
    /// </summary>
    public void ReturnToTitle()
    {
        if (sceneTransition.IsLoading) return;

        if (currentPage.Value != MenuPage.ConfirmReturnToTitle)
            return;

        transitionFailed.Value = false;

        if (!sceneTransition.TryReturnToTitle())
        {
            transitionFailed.Value = true;
        }
    }

    /// <summary>
    /// ゲーム中はメニューを開き、メニュー表示中はゲームに戻る
    /// セーブ画面や設定画面などを開いているときなどはメニューに戻る
    /// </summary>
    public void Back()
    {
        NavigateTo(currentPage.Value == MenuPage.Main ? MenuPage.Closed : MenuPage.Main);
    }

    private void NavigateTo(MenuPage next)
    {
        if (currentPage.Value == next) return;

        // 設定画面を離れるときに自動保存し、失敗したら画面に留まる。
        if (currentPage.Value == MenuPage.Settings && !settings.Save()) return;

        currentPage.Value = next;
    }

    public void Dispose() => currentPage.Dispose();
}

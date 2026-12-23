using R3;
using System;
using UnityEngine;

public sealed class MenuViewModel : IDisposable
{
    private readonly ReactiveProperty<MenuPage> currentPage = new(MenuPage.Closed);

    public ReadOnlyReactiveProperty<MenuPage> CurrentPage => currentPage;

    public bool IsOpen => currentPage.Value != MenuPage.Closed;

    public void Open() => currentPage.Value = MenuPage.Main;

    public void Close() => currentPage.Value = MenuPage.Closed;

    public void OpenSave() => currentPage.Value = MenuPage.Save;

    public void OpenLoad() => currentPage.Value = MenuPage.Load;

    public void OpenSettings() => currentPage.Value = MenuPage.Settings;

    public void ConfirmReturnToTitle()
        => currentPage.Value = MenuPage.ConfirmReturnToTitle;

    /// <summary>
    /// ゲーム中はメニューを開き、メニュー表示中はゲームに戻る
    /// セーブ画面や設定画面などを開いているときなどはメニューに戻る
    /// </summary>
    public void Back()
    {
        currentPage.Value = currentPage.Value switch
        {
            MenuPage.Closed => MenuPage.Main,
            MenuPage.Main => MenuPage.Closed,
            _ => MenuPage.Main
        };
    }

    public void Dispose() => currentPage.Dispose();
}

using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// シーン遷移を管理する
/// </summary>
public sealed class SceneTransitionService
{
    private const string TitleSceneName = "Title";
    private const string GameSceneName = "MenuTest";

    public bool IsLoading { get; private set; }

    /// <summary>
    /// タイトル画面への遷移を開始する
    /// </summary>
    public bool TryReturnToTitle()
    {
        return TryLoadScene(TitleSceneName);
    }

    public bool TryStartGame()
    {
        return TryLoadScene(GameSceneName);
    }

    private bool TryLoadScene(string sceneName)
    {
        if (IsLoading) return false;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                $"シーンが登録されていません: {sceneName}\n" +
                $"シーン名に間違いがない場合は、Biuld Profiles に遷移先のシーンが設定されているか確認してください。");

            return false;
        }

        IsLoading = true;

        try
        {
            var operation = SceneManager.LoadSceneAsync(
                sceneName,
                LoadSceneMode.Single);

            if (operation == null)
            {
                IsLoading = false;
                return false;
            }

            operation.completed += _ => IsLoading = false;

            return true;
        }
        catch (Exception exception)
        {
            IsLoading = false;

            Debug.LogException(exception);

            return false;
        }
    }
}

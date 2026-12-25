using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class PauseService : IDisposable
{
    private readonly InputActionMap playerActionMap;

    private readonly List<InputAction> enabledActions = new();

    private float previousTimeScale;

    //ゲームが一時停止しているか
    public bool IsPaused { get; private set; }

    public PauseService()
    {
        playerActionMap = InputSystem.actions.FindActionMap(
            "Player",
            throwIfNotFound: true);
    }

    // ゲームを一時停止する
    public void Pause()
    {
        if (IsPaused) return;

        IsPaused = true;

        //停止前の時間スケールを記録し、停止解除後に元のスケールに戻せるように
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        // 現在有効になっている入力を記録
        enabledActions.Clear();

        foreach (var action in playerActionMap.actions)
        {
            if (action.enabled)
                enabledActions.Add(action);
        }

        playerActionMap.Disable();
    }

    /// <summary>
    /// ゲームを再開する
    /// TODO: 将来タイトル遷移を実装するときは、シーン読み込み前にも明示的に`Resume()`を呼ぶ
    /// </summary>
    public void Resume()
    {
        if (!IsPaused) return;

        IsPaused = false;

        Time.timeScale = previousTimeScale;

        // 一時停止前に有効だった入力だけを復元
        foreach (var action in enabledActions)
        {
            action.Enable();
        }

        enabledActions.Clear();
    }

    public void Dispose()
    {
        Resume();
    }
}

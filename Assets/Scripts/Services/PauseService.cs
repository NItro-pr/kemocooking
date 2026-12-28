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
    /// TODO: PauseServiceを将来シーンをまたぐSingletonに変更した場合、遷移時に明示的に呼び出す
    /// TODO: タイトル画面で必ず通常速度にしたい場合は、タイトル側の初期化処理で`Time.timeScale = 1f`を設定する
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

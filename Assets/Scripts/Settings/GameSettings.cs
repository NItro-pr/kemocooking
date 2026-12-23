using System;
using R3;
using UnityEngine;

/// <summary>
/// ゲーム全体の設定値を管理する
/// </summary>
public sealed class GameSettings : IDisposable
{
    // 文字送り速度の範囲
    public const float MinTextSpeed = 5f;
    public const float MaxTextSpeed = 60f;

    private readonly GameSettingsRepository repository = new();

    // 設定値の保持
    private readonly ReactiveProperty<float> masterVolume = new();
    private readonly ReactiveProperty<float> bgmVolume = new();
    private readonly ReactiveProperty<float> seVolume = new();
    private readonly ReactiveProperty<float> uiVolume = new();
    private readonly ReactiveProperty<float> textSpeed = new();

    // 外部には読み取り専用で公開
    public ReadOnlyReactiveProperty<float> MasterVolume => masterVolume;
    public ReadOnlyReactiveProperty<float> BgmVolume => bgmVolume;
    public ReadOnlyReactiveProperty<float> SeVolume => seVolume;
    public ReadOnlyReactiveProperty<float> UiVolume => uiVolume;
    public ReadOnlyReactiveProperty<float> TextSpeed => textSpeed;

    /// <summary>
    /// 保存されている設定値を読み込む
    /// </summary>
    public GameSettings()
    {
        Apply(repository.Load());
    }

    private void Apply(GameSettingsData data)
    {
        SetMasterVolume(data.masterVolume);
        SetBgmVolume(data.bgmVolume);
        SetSeVolume(data.seVolume);
        SetUiVolume(data.uiVolume);
        SetTextSpeed(data.textSpeed);
    }

    public void SetMasterVolume(float value)
        => masterVolume.Value = Clamp(value, 0f, 1f);

    public void SetBgmVolume(float value)
        => bgmVolume.Value = Clamp(value, 0f, 1f);

    public void SetSeVolume(float value)
        => seVolume.Value = Clamp(value, 0f, 1f);

    public void SetUiVolume(float value)
        => uiVolume.Value = Clamp(value, 0f, 1f);

    public void SetTextSpeed(float value)
        => textSpeed.Value = Clamp(value, MinTextSpeed, MaxTextSpeed);

    // NaN は Mathf.Clamp を通り抜けるため、保存前に除外する。
    private static float Clamp(float value, float min, float max)
        => float.IsNaN(value) ? min : Mathf.Clamp(value, min, max);

    /// <summary>
    /// デフォルト設定に戻す
    /// </summary>
    public void ResetToDefault() => Apply(new GameSettingsData());

    /// <summary>
    /// 現在の設定値を保存する
    /// </summary>
    /// <returns>ファイルへの保存に成功した場合は true</returns>
    public bool Save()
    {
        return repository.Save(new GameSettingsData
        {
            masterVolume = masterVolume.Value,
            bgmVolume = bgmVolume.Value,
            seVolume = seVolume.Value,
            uiVolume = uiVolume.Value,
            textSpeed = textSpeed.Value
        });
    }

    public void Dispose()
    {
        masterVolume.Dispose();
        bgmVolume.Dispose();
        seVolume.Dispose();
        uiVolume.Dispose();
        textSpeed.Dispose();
    }
}

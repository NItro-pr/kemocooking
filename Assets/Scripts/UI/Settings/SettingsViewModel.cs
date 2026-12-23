using R3;

/// <summary>
/// 設定画面の操作を管理する
/// </summary>
public sealed class SettingsViewModel : System.IDisposable
{
    private readonly GameSettings settings;
    private readonly ReactiveProperty<bool> saveFailed = new(false);

    public ReadOnlyReactiveProperty<bool> SaveFailed => saveFailed;

    // 設定値を読み取り専用で公開
    public ReadOnlyReactiveProperty<float> MasterVolume
        => settings.MasterVolume;

    public ReadOnlyReactiveProperty<float> BgmVolume
        => settings.BgmVolume;

    public ReadOnlyReactiveProperty<float> SeVolume
        => settings.SeVolume;

    public ReadOnlyReactiveProperty<float> UiVolume
        => settings.UiVolume;

    public ReadOnlyReactiveProperty<float> TextSpeed
        => settings.TextSpeed;

    public SettingsViewModel(GameSettings settings)
    {
        this.settings = settings;
    }

    public void SetMasterVolume(float value)
        => settings.SetMasterVolume(value);

    public void SetBgmVolume(float value)
        => settings.SetBgmVolume(value);

    public void SetSeVolume(float value)
        => settings.SetSeVolume(value);

    public void SetUiVolume(float value)
        => settings.SetUiVolume(value);

    public void SetTextSpeed(float value)
        => settings.SetTextSpeed(value);

    /// <summary>
    /// 初期設定に戻す
    /// </summary>
    public void ResetToDefault()
        => settings.ResetToDefault();

    /// <summary>
    /// 設定を保存する
    /// </summary>
    public bool Save()
    {
        bool saved = settings.Save();
        saveFailed.Value = !saved;
        return saved;
    }

    public void Dispose() => saveFailed.Dispose();
}

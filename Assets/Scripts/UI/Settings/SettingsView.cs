using System;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

/// <summary>
/// 設定画面の表示と入力を担当する
/// </summary>
public sealed class SettingsView : MonoBehaviour
{
    [Header("Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider seSlider;
    [SerializeField] private Slider uiSlider;
    [SerializeField] private Slider textSpeedSlider;

    [Header("Value Texts")]
    [SerializeField] private TMP_Text masterValueText;
    [SerializeField] private TMP_Text bgmValueText;
    [SerializeField] private TMP_Text seValueText;
    [SerializeField] private TMP_Text uiValueText;
    [SerializeField] private TMP_Text textSpeedValueText;
    [SerializeField] private TMP_Text saveErrorText;

    [Header("Reset")]
    [SerializeField] private Button resetButton;

    [Inject]
    public void Construct(SettingsViewModel viewModel)
    {
        // スライダーの接続
        BindVolumeSlider(masterSlider, masterValueText, viewModel.MasterVolume, viewModel.SetMasterVolume);
        BindVolumeSlider(bgmSlider, bgmValueText, viewModel.BgmVolume, viewModel.SetBgmVolume);
        BindVolumeSlider(seSlider, seValueText, viewModel.SeVolume, viewModel.SetSeVolume);
        BindVolumeSlider(uiSlider, uiValueText, viewModel.UiVolume, viewModel.SetUiVolume);

        BindSlider(
            textSpeedSlider,
            viewModel.TextSpeed,
            viewModel.SetTextSpeed);

        viewModel.TextSpeed
            .Subscribe(value =>
                textSpeedValueText.text = $"{value:F0}文字/秒")
            .AddTo(this);

        // 初期設定に戻す
        resetButton.OnClickAsObservable()
            .Subscribe(_ => viewModel.ResetToDefault())
            .AddTo(this);

        viewModel.SaveFailed
            .Subscribe(failed => saveErrorText.gameObject.SetActive(failed))
            .AddTo(this);
    }

    private void OnEnable() => masterSlider.Select();

    private void BindVolumeSlider(
        Slider slider,
        TMP_Text valueText,
        ReadOnlyReactiveProperty<float> volume,
        Action<float> setter)
    {
        BindSlider(slider, volume, setter);
        volume.Subscribe(value => valueText.text = $"{value * 100f:F0}%")
            .AddTo(this);
    }

    /// <summary>
    /// スライダーと設定値を双方向に接続する
    /// </summary>
    private void BindSlider(
        Slider slider,
        ReadOnlyReactiveProperty<float> property,
        Action<float> setter)
    {
        // 設定値からスライダーに反映
        property
            .Subscribe(slider.SetValueWithoutNotify)
            .AddTo(this);

        // スライダーから設定値に反映
        slider.OnValueChangedAsObservable()
            .Skip(1)
            .Subscribe(setter)
            .AddTo(this);
    }
}

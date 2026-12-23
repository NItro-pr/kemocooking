using System;
using R3;
using UnityEngine;
using UnityEngine.Audio;
using VContainer.Unity;

/// <summary>
/// ゲーム設定の音量をAudioMixerに反映する
/// </summary>
public sealed class AudioVolumeController : IStartable, IDisposable
{
    // AudioMixerの公開パラメータ名
    private const string MasterVolumeKey = "MasterVolume";
    private const string BgmVolumeKey = "BgmVolume";
    private const string SeVolumeKey = "SeVolume";
    private const string UiVolumeKey = "UiVolume";

    private readonly GameSettings settings;
    private readonly AudioMixer audioMixer;

    private readonly CompositeDisposable disposables = new();

    public AudioVolumeController(
        GameSettings settings,
        AudioMixer audioMixer)
    {
        this.settings = settings;
        this.audioMixer = audioMixer;
    }

    public void Start()
    {
        /*
        Unity公式では、AudioMixer.SetFloat() を以下のタイミングで呼ぶと予期しない動作が発生する可能性があると説明されています。
        - Awake
        - OnEnable
        - RuntimeInitializeLoadType.AfterSceneLoad
        そのため、コンストラクタ内で購読処理を開始する方法は避け、Start以降に実行します。
        https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/audio/audiomixer/setfloat
        */

        // 設定が変更されたらAudioMixerに反映する
        // Pure C# の購読を解除するためにはCompositeDisposableを使う
        // マスター音量
        settings.MasterVolume
            .Subscribe(value => SetVolume(MasterVolumeKey, value))
            .AddTo(disposables);

        // BGM音量
        settings.BgmVolume
            .Subscribe(value => SetVolume(BgmVolumeKey, value))
            .AddTo(disposables);

        // SE音量
        settings.SeVolume
            .Subscribe(value => SetVolume(SeVolumeKey, value))
            .AddTo(disposables);

        // UI操作音量
        settings.UiVolume
            .Subscribe(value => SetVolume(UiVolumeKey, value))
            .AddTo(disposables);
    }

    /// <summary>
    /// 指定したグループの音量を変更する
    /// </summary>
    private void SetVolume(string parameterName, float volume)
    {
        float decibel = ToDecibel(volume);

        if (!audioMixer.SetFloat(parameterName, decibel))
        {
            Debug.LogError(
                $"AudioMixerの音量を変更できませんでした。"
                + $"Parameter = {parameterName}");
        }
    }

    /// <summary>
    /// 0～1の音量をデシベルに変換する
    /// </summary>
    private static float ToDecibel(float volume)
    {
        return 20f * Mathf.Log10(
            Mathf.Max(volume, 0.0001f));
    }

    public void Dispose()
    {
        disposables.Dispose();
    }
}

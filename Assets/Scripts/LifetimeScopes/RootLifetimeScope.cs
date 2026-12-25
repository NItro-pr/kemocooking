using UnityEngine;
using UnityEngine.Audio;
using VContainer;
using VContainer.Unity;

/// <summary>
/// ゲーム全体で共有するインスタンスを管理する
/// </summary>
public sealed class RootLifetimeScope : LifetimeScope
{
    [SerializeField] private AudioMixer audioMixer;

    protected override void Configure(IContainerBuilder builder)
    {
        if (audioMixer == null)
        {
            throw new MissingReferenceException(
                "RootLifetimeScope に AudioMixer を設定してください。");
        }

        // 一時停止管理
        builder.Register<PauseService>(Lifetime.Scoped);

        // ゲーム設定
        builder.Register<GameSettings>(Lifetime.Singleton);

        // AudioMixer
        builder.RegisterInstance(audioMixer);

        // 音量制御
        builder.RegisterEntryPoint<AudioVolumeController>(
            Lifetime.Singleton);
    }
}

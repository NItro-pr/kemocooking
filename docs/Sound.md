# サウンドの設定について

AudioSourceのVolumeとAudioMixerのVolumeは両方とも音量に影響するため、以下のように使い分ける

| 音量調整箇所 | 用途 |
|---|---|
| AudioSource.volume | 音声素材ごとの音量バランス調整 |
| AudioMixerGroupのVolume | プレイヤーが変更する設定音量 |
| MasterのVolume | ゲーム全体の音量調整 |

AudioSourceについては、`Play On Awake` をOFFにしておき、初期音量が反映されてから再生を開始すると、起動直後だけ大きな音が出る問題を防ぎやすくなる。

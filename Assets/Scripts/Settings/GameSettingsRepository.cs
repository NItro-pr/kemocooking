using System;
using System.IO;
using UnityEngine;

/// <summary>
/// ファイルの保存と読み込みを担当する
/// </summary>
public sealed class GameSettingsRepository
{
    private readonly string filePath = Path.Combine(Application.persistentDataPath, "settings.json");

    public GameSettingsData Load()
    {
        if (!File.Exists(filePath))
            return new GameSettingsData();

        try
        {
            string json = File.ReadAllText(filePath);
            if (string.IsNullOrWhiteSpace(json))
                throw new InvalidDataException("設定ファイルが空です。");

            // 古いファイルに存在しない項目には初期値を残す。
            var data = new GameSettingsData();
            JsonUtility.FromJsonOverwrite(json, data);
            return data;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException
                                  or ArgumentException or InvalidDataException)
        {
            Debug.LogWarning($"設定を読み込めないため初期値を使います。{filePath}\n{e.Message}");
            return new GameSettingsData();
        }
    }

    public bool Save(GameSettingsData data)
    {
        string tempPath = filePath + ".tmp";
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));

            // 書き込みが終わるまで、以前の設定ファイルを残す。
            File.WriteAllText(tempPath, JsonUtility.ToJson(data, true));
            if (File.Exists(filePath))
                File.Replace(tempPath, filePath, null);
            else
                File.Move(tempPath, filePath);

            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException
                                  or NotSupportedException)
        {
            Debug.LogError($"設定を保存できませんでした。{filePath}\n{e.Message}");
            return false;
        }
    }
}

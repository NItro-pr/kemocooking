using System;
using UnityEngine;

[Serializable]
public sealed class DialogueLine
{
    public CharacterData character;
    public ExpressionType expression;

    [Tooltip("キャラクター未設定時に表示する話者名")]
    public string speaker;

    [TextArea(3, 10)]
    public string body;
}

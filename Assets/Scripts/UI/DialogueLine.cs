using System;
using UnityEngine;

[Serializable]
public sealed class DialogueLine
{
    public string speaker;

    [TextArea(3, 10)]
    public string body;
}

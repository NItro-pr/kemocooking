using System;
using UnityEngine;

/// <summary>
/// 調理方法別の画像
/// </summary>
[Serializable]
public sealed class ProcessedFoodSprite
{
    public CookingMethod method;
    public Sprite sprite;
}

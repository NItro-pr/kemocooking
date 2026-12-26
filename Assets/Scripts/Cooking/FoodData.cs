using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewFood", menuName = "KemoCooking/Food")]
public sealed class FoodData : ScriptableObject
{
    [SerializeField] private string foodName;
    [SerializeField] private FoodCategory category = FoodCategory.Other;
    [SerializeField] private Sprite icon;
    [SerializeField, Min(1), Tooltip("初期重量 (g)")] private int defaultAmount = 100;

    [SerializeField]
    private ProcessedFoodSprite[] processedSprites = Array.Empty<ProcessedFoodSprite>();

    public string FoodName => foodName;
    public FoodCategory Category => category;
    public Sprite Icon => icon;
    public int DefaultAmount => defaultAmount;

    public Sprite GetSprite(CookingMethod method)
    {
        // 未加工の場合は元の画像を返す
        if (method == CookingMethod.None)
            return icon;

        foreach (var item in processedSprites)
        {
            if (item.method == method && item.sprite != null)
                return item.sprite;
        }

        Debug.LogWarning($"食材 {foodName} に {method} の調理後の画像が用意されていません");
        return icon;
    }
}

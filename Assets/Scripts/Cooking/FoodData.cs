using UnityEngine;

[CreateAssetMenu(fileName = "NewFood", menuName = "KemoCooking/Food")]
public sealed class FoodData : ScriptableObject
{
    [SerializeField] private string foodName;
    [SerializeField] private FoodCategory category = FoodCategory.Other;
    [SerializeField] private Sprite icon;
    [SerializeField, Min(1), Tooltip("初期重量 (g)")] private int defaultAmount = 100;

    public string FoodName => foodName;
    public FoodCategory Category => category;
    public Sprite Icon => icon;
    public int DefaultAmount => defaultAmount;
}

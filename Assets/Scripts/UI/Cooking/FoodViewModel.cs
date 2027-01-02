using R3;
using System;

public class FoodViewModel : IDisposable
{
    private readonly CookingService cooking;

    private readonly ReactiveProperty<FoodInstance?> currentFood = new(null);

    public ReadOnlyReactiveProperty<FoodInstance?> CurrentFood => currentFood;

    public FoodViewModel(CookingService cooking)
    {
        this.cooking = cooking;
    }

    public void Initialize(FoodData food)
    {
        currentFood.Value = cooking.AddFood(food);
    }

    /// <summary>
    /// 器具に移したときは枠を空け、取り出し・調理時には既存の食材を表示する。
    /// </summary>
    /// <param name="food">nullなら食材の表示枠を空にする。nullじゃなかったらfoodを表示</param>
    internal void SetFood(FoodInstance? food)
    {
        if (!currentFood.IsDisposed) currentFood.Value = food;
    }

    public void Cook(CookingMethod method)
    {
        if (currentFood.Value == null) return;
        if (method == CookingMethod.None) return;

        currentFood.Value = cooking.Cook(method, currentFood.Value);
    }

    public void Dispose()
    {
        currentFood.Dispose();
    }
}

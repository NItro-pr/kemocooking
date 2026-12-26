using R3;
using System;

public class CookingViewModel : IDisposable
{
    private readonly CookingService cooking;

    private readonly ReactiveProperty<FoodInstance?> currentFood = new(null);

    public ReadOnlyReactiveProperty<FoodInstance?> CurrentFood => currentFood;

    public CookingViewModel(CookingService cooking)
    {
        this.cooking = cooking;
    }

    public void Initialize(FoodData food)
    {
        currentFood.Value = cooking.AddFood(food);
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

using System;
using System.Collections.Generic;
using System.Linq;
using R3;

/// <summary>器具の中身と、取り出した食材を戻す調理台の表示枠を管理する。</summary>
public sealed class CookingContainerViewModel : IDisposable
{
    private readonly CookingContainer container;

    // 入れた食材が元々どの食材UIに表示されていたのかを記録する。食材を取り出したときに元の位置に戻せるようにするため
    private readonly Dictionary<FoodInstance, FoodViewModel> sources = new();
    private readonly ReactiveProperty<IReadOnlyList<FoodInstance>> ingredients =
        new(Array.Empty<FoodInstance>());
    private readonly ReactiveProperty<int> totalAmount = new(0);
    private readonly ReactiveProperty<bool> canCook = new(false);

    public ReadOnlyReactiveProperty<IReadOnlyList<FoodInstance>> Ingredients => ingredients;
    public ReadOnlyReactiveProperty<int> TotalAmount => totalAmount;
    public ReadOnlyReactiveProperty<bool> CanCook => canCook;

    public CookingContainerViewModel(CookingService cooking, CookingMethod method)
    {
        container = new CookingContainer(cooking, method);
    }

    /// <summary>
    /// 食材の追加処理
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public bool TryAdd(FoodViewModel source)
    {
        var food = source.CurrentFood.CurrentValue;
        if (food == null || food.Amount > int.MaxValue - container.TotalAmount) return false;
        if (!container.TryAdd(food)) return false;

        sources.Add(food, source);
        source.SetFood(null);
        Refresh();
        return true;
    }

    public bool TryRemove(FoodInstance food)
    {
        if (!sources.TryGetValue(food, out var source) || !container.TryRemove(food)) return false;

        sources.Remove(food);
        source.SetFood(food);
        Refresh();
        return true;
    }

    public FoodInstance? Cook()
    {
        if (container.IsEmpty) return null;

        // 最初の食材の枠を再利用する。結果はすでに調理台に登録されている。
        var destination = sources[container.Ingredients[0]];
        var result = container.Cook();
        sources.Clear();
        destination.SetFood(result);
        Refresh();
        return result;
    }

    /// <summary>
    /// 表示を更新
    /// </summary>
    private void Refresh()
    {
        ingredients.Value = container.Ingredients.ToArray();
        totalAmount.Value = container.TotalAmount;
        canCook.Value = !container.IsEmpty;
    }

    public void Dispose()
    {
        foreach (var food in container.Ingredients.ToArray())
        {
            if (container.TryRemove(food))
                sources[food].SetFood(food);
        }
        sources.Clear();
        ingredients.Dispose();
        totalAmount.Dispose();
        canCook.Dispose();
    }
}

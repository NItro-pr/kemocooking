using System;
using System.Collections.Generic;

/// <summary>調理台にある食材を管理し、調理した分を結果と置き換える。</summary>
public sealed class CookingService
{
    private readonly List<FoodInstance> foods = new();

    /// <summary>調理台にあり、器具への投入や直接調理に使える食材。</summary>
    public IReadOnlyList<FoodInstance> AvailableFoods { get; }

    public CookingService()
    {
        AvailableFoods = foods.AsReadOnly();
    }

    /// <summary>指定した重量 (g) の食材を追加する。省略時は食材の初期重量を使う。</summary>
    public FoodInstance AddFood(FoodData food, int? amount = null)
    {
        if (food == null) throw new ArgumentNullException(nameof(food));

        var instance = new FoodInstance(food, amount ?? food.DefaultAmount);
        foods.Add(instance);
        return instance;
    }

    // 食材は調理台か、いずれか1つの器具だけが保持する。
    internal bool TryTake(FoodInstance food) => foods.Remove(food);

    internal void ReturnToTable(FoodInstance food) => foods.Add(food);

    internal static void ValidateMethod(CookingMethod method)
    {
        if (method == CookingMethod.None || !Enum.IsDefined(typeof(CookingMethod), method))
            throw new ArgumentOutOfRangeException(nameof(method));
    }

    /// <summary>
    /// 調理を実行する
    /// </summary>
    /// <param name="method">調理方法</param>
    /// <param name="ingredients">これまでの調理結果。初めての調理はAddFood()で行う</param>
    /// <returns>調理結果</returns>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="InvalidOperationException"></exception>
    public FoodInstance Cook(CookingMethod method, params FoodInstance[] ingredients)
    {
        return CookFrom(foods, method, ingredients);
    }

    internal FoodInstance CookAll(CookingMethod method, List<FoodInstance> contents)
    {
        return CookFrom(contents, method, contents.ToArray());
    }

    private FoodInstance CookFrom(List<FoodInstance> source, CookingMethod method, FoodInstance[] ingredients)
    {
        ValidateMethod(method);
        if (ingredients == null || ingredients.Length == 0)
            throw new ArgumentException("食材が必要です。", nameof(ingredients));
        if (method == CookingMethod.Cut && ingredients.Length != 1)
            throw new ArgumentException("切ることができる食材は1つです。", nameof(ingredients));

        var selected = new HashSet<FoodInstance>();
        foreach (var ingredient in ingredients)
        {
            if (ingredient == null || !selected.Add(ingredient))
                throw new ArgumentException("食材が未指定または重複しています。", nameof(ingredients));
            if (!source.Contains(ingredient))
                throw new InvalidOperationException("調理台にない食材は使用できません。");
        }

        // 重量の計算も含め、調理結果が確定するまで元の食材を消費しない。
        var result = new FoodInstance(method, ingredients);
        source.RemoveAll(selected.Contains);
        foods.Add(result);
        return result;
    }
}

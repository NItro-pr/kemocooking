using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// 食材または1工程の調理結果。元の食材は葉、調理工程はその親として記録する。
/// </summary>
public sealed class FoodInstance
{
    // 未加工の食材だけがマスターデータを持つ。
    public FoodData BaseFood { get; }
    public int Amount { get; }
    public CookingMethod Method { get; }
    public IReadOnlyList<FoodInstance> Ingredients { get; }
    public bool IsUnprocessed => Method == CookingMethod.None;

    /// <summary>
    /// 未加工の食材を生成する
    /// </summary>
    /// <param name="food">食材</param>
    /// <param name="amount">量</param>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="ArgumentOutOfRangeException"></exception>
    internal FoodInstance(FoodData food, int amount)
    {
        if (food == null) throw new ArgumentNullException(nameof(food));
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));

        BaseFood = food;
        Amount = amount;
        Method = CookingMethod.None;
        Ingredients = Array.Empty<FoodInstance>();
    }

    /// <summary>
    /// 調理済みの食材を生成する
    /// </summary>
    /// <param name="method">調理方法</param>
    /// <param name="ingredients">これまでの調理結果</param>
    internal FoodInstance(CookingMethod method, FoodInstance[] ingredients)
    {
        Method = method;
        Ingredients = Array.AsReadOnly(ingredients.ToArray());
        Amount = Ingredients.Sum(food => food.Amount);
    }

    /// <summary>中間の工程を除き、使用した元の食材を投入順に列挙する。</summary>
    public IEnumerable<FoodInstance> GetBaseIngredients()
    {
        if (IsUnprocessed)
        {
            yield return this;
            yield break;
        }

        foreach (var ingredient in Ingredients)
        {
            foreach (var food in ingredient.GetBaseIngredients())
                yield return food;
        }
    }
}

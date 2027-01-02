using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// 調理器具ごとに食材を投入順に保持し、まとめて調理する。
/// </summary>
public sealed class CookingContainer
{
    private readonly CookingService cooking;
    private readonly List<FoodInstance> ingredients = new();

    /// <summary>調理方法</summary>
    public CookingMethod Method { get; }

    /// <summary>入っている食材</summary>
    public IReadOnlyList<FoodInstance> Ingredients { get; }

    /// <summary>食材が入っていないか</summary>
    public bool IsEmpty => ingredients.Count == 0;

    /// <summary>食材の合計重量 (g)</summary>
    public int TotalAmount => ingredients.Sum(food => food.Amount);

    public CookingContainer(CookingService cooking, CookingMethod method)
    {
        this.cooking = cooking ?? throw new ArgumentNullException(nameof(cooking));
        CookingService.ValidateMethod(method);
        Method = method;
        Ingredients = ingredients.AsReadOnly();
    }

    /// <summary>調理台から食材を移す。ほかの器具にある食材は投入できない。</summary>
    public bool TryAdd(FoodInstance? food)
    {
        if (Method == CookingMethod.Cut && !IsEmpty) return false;
        if (food == null || !cooking.TryTake(food)) return false;

        ingredients.Add(food);
        return true;
    }

    /// <summary>この器具から食材を取り出し、調理台に戻す。</summary>
    public bool TryRemove(FoodInstance? food)
    {
        if (food == null || !ingredients.Remove(food)) return false;

        cooking.ReturnToTable(food);
        return true;
    }

    /// <summary>中身を一括調理して結果を調理台に置く。失敗時は中身を保持する。</summary>
    public FoodInstance Cook()
    {
        if (IsEmpty)
            throw new InvalidOperationException("食材が入っていません。");

        return cooking.CookAll(Method, ingredients);
    }
}

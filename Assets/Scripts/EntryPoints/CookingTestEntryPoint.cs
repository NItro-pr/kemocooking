using System.Linq;
using System.Text;
using UnityEngine;
using VContainer.Unity;

public sealed class CookingTestEntryPoint : IStartable
{
    private readonly CookingService cooking;
    private readonly FoodData carrot;
    private readonly FoodData beef;
    private readonly FoodData egg;

    public CookingTestEntryPoint(CookingService cooking, FoodData carrot, FoodData beef, FoodData egg)
    {
        this.cooking = cooking;
        this.carrot = carrot;
        this.beef = beef;
        this.egg = egg;
    }

    public void Start()
    {
        var cutCarrot = cooking.Cook(CookingMethod.Cut, cooking.AddFood(carrot));
        var mixture = cooking.Cook(CookingMethod.Blend, cutCarrot, cooking.AddFood(beef), cooking.AddFood(egg));
        var dish = cooking.Cook(CookingMethod.Grill, mixture);

        var log = new StringBuilder();
        log.AppendLine($"【調理結果】総重量：{dish.Amount}g");
        AppendTree(log, dish, 0);
        log.AppendLine("【使用食材】");

        int vegetables = 0;
        foreach (var group in dish.GetBaseIngredients().GroupBy(food => food.BaseFood))
        {
            int amount = group.Sum(food => food.Amount);
            log.AppendLine($"{group.Key.FoodName}：{amount}g");
            if (group.Key.Category == FoodCategory.Vegetable)
                vegetables += amount;
        }

        log.Append($"野菜の割合：{100.0 * vegetables / dish.Amount:F1}%");
        Debug.Log(log.ToString());
    }

    private static void AppendTree(StringBuilder log, FoodInstance food, int depth)
    {
        string name = food.Method switch
        {
            CookingMethod.Cut => "切る",
            CookingMethod.Blend => "ミキサー",
            CookingMethod.Grill => "焼く",
            CookingMethod.Fry => "揚げる",
            CookingMethod.Simmer => "煮る",
            _ => food.BaseFood.FoodName
        };

        log.Append(' ', depth * 4).AppendLine($"{name}（{food.Amount}g）");
        foreach (var ingredient in food.Ingredients)
            AppendTree(log, ingredient, depth + 1);
    }
}

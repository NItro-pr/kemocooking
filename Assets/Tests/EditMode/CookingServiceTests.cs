using System;
using System.Linq;
using NUnit.Framework;
using UnityEditor;

public sealed class CookingServiceTests
{
    private CookingService cooking;
    private FoodData carrot;
    private FoodData beef;
    private FoodData egg;

    [SetUp]
    public void SetUp()
    {
        cooking = new CookingService();
        carrot = AssetDatabase.LoadAssetAtPath<FoodData>("Assets/Data/Foods/Vegetables/Carrot.asset");
        beef = AssetDatabase.LoadAssetAtPath<FoodData>("Assets/Data/Foods/Meats/Beef.asset");
        egg = AssetDatabase.LoadAssetAtPath<FoodData>("Assets/Data/Foods/Others/Egg.asset");
    }

    [Test]
    public void Cook_PreservesEachIngredientsHistoryAndWeight()
    {
        var raw = cooking.AddFood(carrot);
        var cut = cooking.Cook(CookingMethod.Cut, raw);
        var meat = cooking.AddFood(beef);
        var wholeEgg = cooking.AddFood(egg);
        var mixture = cooking.Cook(CookingMethod.Blend, cut, meat, wholeEgg);
        var dish = cooking.Cook(CookingMethod.Grill, mixture);

        Assert.That(dish.Amount, Is.EqualTo(300));
        Assert.That(dish.Method, Is.EqualTo(CookingMethod.Grill));
        Assert.That(dish.Ingredients.Single(), Is.SameAs(mixture));
        Assert.That(mixture.Ingredients, Is.EqualTo(new[] { cut, meat, wholeEgg }));
        Assert.That(cut.Ingredients.Single(), Is.SameAs(raw));
        Assert.That(raw.IsUnprocessed, Is.True);
        var leaves = dish.GetBaseIngredients().ToArray();
        Assert.That(leaves, Is.EqualTo(new[] { raw, meat, wholeEgg }));
        Assert.That(leaves.Where(x => x.BaseFood.Category == FoodCategory.Vegetable)
            .Sum(x => x.Amount), Is.EqualTo(100));
        Assert.That(cooking.AvailableFoods, Is.EqualTo(new[] { dish }));
    }

    [Test]
    public void Cook_AllowsUnusualCombinationsAndRepeatedCooking()
    {
        var first = cooking.AddFood(carrot, 7);
        var second = cooking.AddFood(carrot, 19);
        var unused = cooking.AddFood(egg);
        var inputs = new[] { first, second };
        var fried = cooking.Cook(CookingMethod.Fry, inputs);
        inputs[0] = unused;
        var soup = cooking.Cook(CookingMethod.Simmer, fried, cooking.AddFood(beef, 10));
        var slicedSoup = cooking.Cook(CookingMethod.Cut, soup);

        Assert.That(slicedSoup.Amount, Is.EqualTo(36));
        Assert.That(fried.Ingredients, Is.EqualTo(new[] { first, second }));
        Assert.That(cooking.AvailableFoods, Is.EqualTo(new[] { unused, slicedSoup }));
    }

    [Test]
    public void Cook_RejectsDuplicateConsumedAndForeignInputsWithoutConsumingOthers()
    {
        var raw = cooking.AddFood(carrot);
        var other = new CookingService().AddFood(beef);
        Assert.Throws<ArgumentException>(() => cooking.Cook(CookingMethod.Blend, raw, raw));
        var cut = cooking.Cook(CookingMethod.Cut, raw);
        Assert.Throws<InvalidOperationException>(() => cooking.Cook(CookingMethod.Fry, cut, raw));
        Assert.Throws<InvalidOperationException>(() => cooking.Cook(CookingMethod.Grill, cut, other));
        Assert.That(cooking.AvailableFoods, Is.EqualTo(new[] { cut }));
    }

    [Test]
    public void InvalidOperations_LeaveFoodUnchanged()
    {
        Assert.Throws<ArgumentNullException>(() => cooking.AddFood(null));
        Assert.Throws<ArgumentOutOfRangeException>(() => cooking.AddFood(carrot, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => cooking.AddFood(carrot, -1));
        var a = cooking.AddFood(carrot, int.MaxValue);
        var b = cooking.AddFood(egg);
        Assert.Throws<ArgumentException>(() => cooking.Cook(CookingMethod.Blend));
        Assert.Throws<ArgumentException>(() => cooking.Cook(CookingMethod.Grill, a, null));
        Assert.Throws<ArgumentException>(() => cooking.Cook(CookingMethod.Cut, a, b));
        Assert.Throws<ArgumentOutOfRangeException>(() => cooking.Cook(CookingMethod.None, a));
        Assert.Throws<ArgumentOutOfRangeException>(() => cooking.Cook((CookingMethod)999, a));
        Assert.Throws<OverflowException>(() => cooking.Cook(CookingMethod.Simmer, a, b));
        Assert.That(cooking.AvailableFoods, Is.EqualTo(new[] { a, b }));
    }
}

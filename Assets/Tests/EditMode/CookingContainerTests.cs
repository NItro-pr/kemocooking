using System;
using NUnit.Framework;
using UnityEditor;

public sealed class CookingContainerTests
{
    private CookingService cooking;
    private CookingContainer bowl;
    private CookingContainer pan;
    private FoodData carrot;
    private FoodData beef;
    private FoodData egg;

    [SetUp]
    public void SetUp()
    {
        cooking = new CookingService();
        bowl = new CookingContainer(cooking, CookingMethod.Blend);
        pan = new CookingContainer(cooking, CookingMethod.Grill);
        carrot = AssetDatabase.LoadAssetAtPath<FoodData>("Assets/Data/Foods/Vegetables/Carrot.asset");
        beef = AssetDatabase.LoadAssetAtPath<FoodData>("Assets/Data/Foods/Meats/Beef.asset");
        egg = AssetDatabase.LoadAssetAtPath<FoodData>("Assets/Data/Foods/Others/Egg.asset");
    }

    [Test]
    public void Cook_BlendsAllIngredientsInOrderAndAllowsGrillingTheResult()
    {
        var cutCarrot = cooking.Cook(CookingMethod.Cut, cooking.AddFood(carrot));
        var cutBeef = cooking.Cook(CookingMethod.Cut, cooking.AddFood(beef));
        var wholeEgg = cooking.AddFood(egg);
        Assert.That(bowl.TryAdd(cutCarrot), Is.True);
        Assert.That(bowl.TryAdd(cutBeef), Is.True);
        Assert.That(bowl.TryAdd(wholeEgg), Is.True);
        Assert.That(bowl.TotalAmount, Is.EqualTo(300));
        Assert.That(cooking.AvailableFoods, Is.Empty);

        var mixture = bowl.Cook();
        Assert.That(mixture.Method, Is.EqualTo(CookingMethod.Blend));
        Assert.That(mixture.Ingredients, Is.EqualTo(new[] { cutCarrot, cutBeef, wholeEgg }));
        Assert.That(bowl.IsEmpty, Is.True);
        Assert.That(bowl.TotalAmount, Is.Zero);
        Assert.That(bowl.TryAdd(wholeEgg), Is.False);
        Assert.Throws<InvalidOperationException>(() => bowl.Cook());

        Assert.That(pan.TryAdd(mixture), Is.True);
        var dish = pan.Cook();
        Assert.That(dish.Method, Is.EqualTo(CookingMethod.Grill));
        Assert.That(dish.Ingredients, Is.EqualTo(new[] { mixture }));
        Assert.That(dish.Amount, Is.EqualTo(300));
        Assert.That(cooking.AvailableFoods, Is.EqualTo(new[] { dish }));
    }

    [Test]
    public void HeldFood_CannotBeReusedUntilRemovedByItsContainer()
    {
        var first = cooking.AddFood(carrot, 20);
        var second = cooking.AddFood(carrot, 30);
        Assert.That(bowl.TryAdd(first), Is.True);
        Assert.That(bowl.TryAdd(first), Is.False);
        Assert.That(pan.TryAdd(first), Is.False);
        Assert.That(pan.TryRemove(first), Is.False);
        Assert.Throws<InvalidOperationException>(() => cooking.Cook(CookingMethod.Grill, second, first));
        Assert.That(cooking.AvailableFoods, Is.EqualTo(new[] { second }));

        Assert.That(bowl.TryAdd(second), Is.True);
        Assert.That(bowl.TryRemove(first), Is.True);
        Assert.That(bowl.TryRemove(first), Is.False);
        Assert.That(bowl.TotalAmount, Is.EqualTo(30));
        Assert.That(cooking.AvailableFoods, Is.EqualTo(new[] { first }));
        Assert.That(pan.TryAdd(first), Is.True);
        Assert.That(pan.Cook().Ingredients, Is.EqualTo(new[] { first }));
        Assert.That(bowl.Ingredients, Is.EqualTo(new[] { second }));
    }

    [Test]
    public void TryAdd_RejectsMissingConsumedAndForeignFood()
    {
        var foreign = new CookingService().AddFood(carrot);
        var raw = cooking.AddFood(carrot);
        var cut = cooking.Cook(CookingMethod.Cut, raw);
        Assert.That(bowl.TryAdd(null), Is.False);
        Assert.That(bowl.TryRemove(null), Is.False);
        Assert.That(bowl.TryAdd(foreign), Is.False);
        Assert.That(bowl.TryAdd(raw), Is.False);
        Assert.That(bowl.IsEmpty, Is.True);
        Assert.That(cooking.AvailableFoods, Is.EqualTo(new[] { cut }));
    }

    [Test]
    public void Cook_OverflowKeepsContentsAndAllowsRetry()
    {
        var large = cooking.AddFood(beef, int.MaxValue);
        var extra = cooking.AddFood(egg, 1);
        bowl.TryAdd(large);
        bowl.TryAdd(extra);

        Assert.Throws<OverflowException>(() => bowl.Cook());
        Assert.That(bowl.Ingredients, Is.EqualTo(new[] { large, extra }));
        Assert.That(cooking.AvailableFoods, Is.Empty);
        Assert.That(pan.TryAdd(extra), Is.False);
        Assert.That(bowl.TryRemove(extra), Is.True);
        var result = bowl.Cook();
        Assert.That(cooking.AvailableFoods, Is.EqualTo(new[] { extra, result }));
    }

    [Test]
    public void Cut_RejectsSecondIngredientWithoutTakingIt()
    {
        var board = new CookingContainer(cooking, CookingMethod.Cut);
        var first = cooking.AddFood(carrot);
        var second = cooking.AddFood(beef);
        Assert.That(board.TryAdd(first), Is.True);
        Assert.That(board.TryAdd(second), Is.False);
        Assert.That(cooking.AvailableFoods, Is.EqualTo(new[] { second }));
        Assert.That(board.Cook().Ingredients, Is.EqualTo(new[] { first }));
    }

    [Test]
    public void Constructor_RejectsMissingServiceAndInvalidMethods()
    {
        Assert.Throws<ArgumentNullException>(() => new CookingContainer(null, CookingMethod.Blend));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CookingContainer(cooking, CookingMethod.None));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CookingContainer(cooking, (CookingMethod)999));
    }
}

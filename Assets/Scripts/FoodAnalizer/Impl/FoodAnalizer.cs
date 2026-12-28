public class FoodAnalizer : IFoodAnalizer
{
    private FoodInstance FoodInstance { get; init; }

    public FoodAnalizer(FoodInstance foodInstance)
    {
        FoodInstance = foodInstance;
    }

    /// <summary>
    /// 仮
    /// </summary>
    /// <returns>0を返す</returns>
    public int Deliciolusness()
    {
        return 0;
    }
}

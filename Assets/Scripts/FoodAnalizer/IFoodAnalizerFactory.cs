/// <summary>
/// IFoodAnalizer のファクトリ
/// </summary>
public interface IFoodAnalizerFactory
{
    IFoodAnalizer Create(FoodInstance foodInstance);
}

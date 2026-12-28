using System;
using System.Collections.Generic;
using System.Text;

internal class FoodAnalizerFactory : IFoodAnalizerFactory
{
    public IFoodAnalizer Create(FoodInstance foodInstance)
    {
        return new FoodAnalizer(foodInstance);
    }
}

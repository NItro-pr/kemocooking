using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 食材の画像・名前・重量の表示を担当する
/// 調理台と調理器具の両方で食材を表示する必要があるため、従来の FoodView から画像表示の責務を分離
/// 調理台と器具の中で共通の食材表示。混ぜたものには器具の画像を使う。
/// </summary>
[RequireComponent(typeof(Image))]
[DisallowMultipleComponent]
public sealed class FoodIconView : MonoBehaviour
{
    [SerializeField] private TMP_Text caption;
    [SerializeField] private Sprite mixedIcon;
    [SerializeField] private Sprite grilledIcon;

    private readonly Image[] previews = new Image[3];

    public void Render(FoodInstance food)
    {
        var image = GetComponent<Image>();
        var source = food;
        while (source.Method != CookingMethod.Blend && source.Ingredients.Count == 1)
            source = source.Ingredients[0];

        foreach (var preview in previews)
            if (preview != null) preview.enabled = false;

        string title;
        if (source.IsUnprocessed)
        {
            image.sprite = source.BaseFood.GetSprite(food.Method);
            title = source.BaseFood.FoodName;
        }
        else
        {
            image.sprite = food.Method == CookingMethod.Grill ? grilledIcon : mixedIcon;
            RenderPreviews(food);
            title = food.Method switch
            {
                CookingMethod.Grill => "焼いた食材",
                CookingMethod.Cut => "切った食材",
                _ => "混ぜた食材"
            };
        }
        caption.text = $"{title}  {food.Amount}g";
    }

    // 器具の上に元の食材を最大3つ重ね、空の器具と区別する。
    private void RenderPreviews(FoodInstance food)
    {
        var items = food.GetBaseIngredients().Take(previews.Length).ToArray();
        for (int i = 0; i < items.Length; i++)
        {
            if (previews[i] == null)
            {
                var child = new GameObject("Ingredient", typeof(RectTransform), typeof(Image));
                child.layer = gameObject.layer;
                child.transform.SetParent(transform, false);
                previews[i] = child.GetComponent<Image>();
                previews[i].raycastTarget = false;
                previews[i].preserveAspect = true;
            }

            var preview = previews[i];
            preview.enabled = true;
            preview.sprite = items[i].BaseFood.Icon;
            var center = new Vector2(0.5f + (i - (items.Length - 1) * 0.5f) * 0.24f,
                food.Method == CookingMethod.Grill ? 0.5f : 0.72f);
            var rect = preview.rectTransform;
            rect.anchorMin = center - Vector2.one * 0.15f;
            rect.anchorMax = center + Vector2.one * 0.15f;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }
    }
}

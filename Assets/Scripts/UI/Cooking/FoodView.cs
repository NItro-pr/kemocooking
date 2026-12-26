using R3;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VContainer;

/// <summary>
/// 食材側のドラッグ処理
/// </summary>
public sealed class FoodView : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [SerializeField] private Image image;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Canvas canvas;

    private RectTransform rectTransform;
    private Vector2 startPosition;

    [Inject]
    public void Construct(CookingViewModel viewModel)
    {
        viewModel.CurrentFood
            .Subscribe(Render)
            .AddTo(this);
    }

    private void Render(FoodInstance? food)
    {
        if (food == null) return;

        var originalFood = food.GetBaseIngredients()
            .First().BaseFood;

        image.sprite = originalFood.GetSprite(food.Method);
    }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        startPosition = rectTransform.anchoredPosition;

        //ドラッグ中の食材がマウスの判定を遮って調理器具がドロップを受け取れなくなるのを防ぐ
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition +=
            eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition = startPosition;

        canvasGroup.blocksRaycasts = true;
    }

    public void SetIcon(Sprite sprite)
    {
        image.sprite = sprite;
    }
}

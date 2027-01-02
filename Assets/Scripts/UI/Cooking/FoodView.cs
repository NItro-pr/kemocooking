using R3;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VContainer;

/// <summary>
/// 食材側のドラッグ処理
/// </summary>
[RequireComponent(typeof(Image))]
[RequireComponent(typeof(CanvasGroup))]
public sealed class FoodView : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [Header("食材データ")]
    [SerializeField] private FoodData foodData;

    private Image image;
    private CanvasGroup canvasGroup;
    private Canvas canvas;

    private FoodViewModel viewModel;

    private RectTransform rectTransform;
    private Vector2 startPosition;

    [Inject]
    public void Construct(FoodViewModel viewModel)
    {
        this.viewModel = viewModel;

        //表示に必要なものを取得
        // image は Subscribe の Render で使われるためそれより先に取得しておく
        image = GetComponent<Image>();
        canvasGroup = GetComponent<CanvasGroup>();
        canvas = GetComponentInParent<Canvas>();
        rectTransform = GetComponent<RectTransform>();

        viewModel.Initialize(foodData);

        viewModel.CurrentFood
            .Subscribe(Render)
            .AddTo(this);

        viewModel.AddTo(this);
    }

    public void Cook(CookingMethod method)
    {
        viewModel.Cook(method);
    }


    private void Render(FoodInstance? food)
    {
        if (food == null) return;

        var originalFood = food.GetBaseIngredients()
            .First().BaseFood;

        image.sprite = originalFood.GetSprite(food.Method);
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

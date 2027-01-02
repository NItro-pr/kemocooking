using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VContainer;

/// <summary>
/// 食材側のドラッグ処理
/// </summary>
[RequireComponent(typeof(Image), typeof(FoodIconView))]
[RequireComponent(typeof(CanvasGroup))]
public sealed class FoodView : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [Header("食材データ")]
    [SerializeField] private FoodData foodData;

    private FoodIconView icon;
    private CanvasGroup canvasGroup;
    private Canvas canvas;

    internal FoodViewModel ViewModel { get; private set; }

    private RectTransform rectTransform;
    private Vector2 startPosition;

    public FoodInstance? CurrentFood => ViewModel.CurrentFood.CurrentValue;

    [Inject]
    public void Construct(FoodViewModel viewModel)
    {
        ViewModel = viewModel;

        icon = GetComponent<FoodIconView>();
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
        ViewModel.Cook(method);
    }

    private void Render(FoodInstance? food)
    {
        // ドロップ後も OnEndDrag が届くように GameObject は有効なままにする。
        canvasGroup.alpha = food == null ? 0 : 1;
        canvasGroup.blocksRaycasts = food != null;
        if (food != null) icon.Render(food);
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

        canvasGroup.blocksRaycasts = CurrentFood != null;
    }

    public void SetIcon(Sprite sprite)
    {
        GetComponent<Image>().sprite = sprite;
    }
}

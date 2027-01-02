using System;
using System.Collections.Generic;
using R3;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VContainer;

/// <summary>食材をドロップで受け取り、中身のクリックで取り出す調理器具。</summary>
public sealed class CookingContainerView : MonoBehaviour, IDropHandler
{
    [SerializeField] private CookingMethod method;
    [SerializeField] private Button ingredientTemplate; // 調理器具内の食材アイコンの雛形
    [SerializeField] private TMP_Text totalAmountText;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private Button cookButton;

    private CookingContainerViewModel viewModel;
    private readonly List<Button> buttons = new();

    [Inject]
    public void Construct(Func<CookingMethod, CookingContainerViewModel> create)
    {
        viewModel = create(method);
        ingredientTemplate.gameObject.SetActive(false);

        viewModel.Ingredients.Subscribe(RenderIngredients).AddTo(this);
        viewModel.TotalAmount.Subscribe(grams => totalAmountText.text = $"合計  {grams}g").AddTo(this);
        viewModel.CanCook.Subscribe(canCook => cookButton.interactable = canCook).AddTo(this);
        cookButton.OnClickAsObservable().Subscribe(_ => viewModel.Cook()).AddTo(this);
        viewModel.AddTo(this);
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null && eventData.pointerDrag.TryGetComponent<FoodView>(out var food))
            viewModel.TryAdd(food.ViewModel);
    }

    private void RenderIngredients(IReadOnlyList<FoodInstance> foods)
    {
        hintText.text = foods.Count == 0 ? "食材をここにドラッグ" : "食材をクリックで取り出す";

        while (buttons.Count < foods.Count)
        {
            int index = buttons.Count;
            var button = Instantiate(ingredientTemplate, ingredientTemplate.transform.parent);
            button.onClick.AddListener(() => viewModel.TryRemove(viewModel.Ingredients.CurrentValue[index]));
            buttons.Add(button);
        }

        for (int i = 0; i < buttons.Count; i++)
        {
            buttons[i].gameObject.SetActive(i < foods.Count);
            if (i < foods.Count)
                buttons[i].GetComponent<FoodIconView>().Render(foods[i]);
        }
    }
}

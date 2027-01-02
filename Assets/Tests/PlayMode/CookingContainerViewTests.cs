#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public sealed class CookingContainerViewTests
{
    [UnityTest]
    public IEnumerator Bowl_ReturnsCutFoodAndProducesOneDraggableMixture()
    {
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
            "Assets/Scenes/Test/CookingUITest.unity", new LoadSceneParameters(LoadSceneMode.Single));
        yield return null;

        var carrot = GameObject.Find("CarrotImage").GetComponent<FoodView>();
        var beef = GameObject.Find("BeefImage").GetComponent<FoodView>();
        var egg = GameObject.Find("EggImage").GetComponent<FoodView>();
        var board = GameObject.Find("CuttingBoard").transform;
        var bowl = GameObject.Find("Bowl").transform;
        var mix = bowl.Find("BlendButton").GetComponent<Button>();
        var contents = bowl.Find("Ingredients");
        var total = bowl.Find("TotalAmount").GetComponent<TMP_Text>();
        Assert.That(mix.interactable, Is.False);

        Drop(carrot, board);
        Drop(beef, board);
        var cutCarrot = carrot.CurrentFood;
        var cutBeef = beef.CurrentFood;
        var wholeEgg = egg.CurrentFood;
        Assert.That(cutCarrot.Method, Is.EqualTo(CookingMethod.Cut));

        Drop(carrot, bowl.Find("Image"));
        Drop(beef, bowl.Find("Image"));
        Drop(egg, bowl.Find("Image"));
        yield return null;
        Assert.That(contents.GetComponentsInChildren<Button>().Length, Is.EqualTo(3));
        Assert.That(beef.CurrentFood, Is.Null);
        Assert.That(beef.GetComponent<CanvasGroup>().blocksRaycasts, Is.False);
        Assert.That(total.text, Does.Contain("300g"));

        Click(contents.GetComponentsInChildren<Button>()[1]);
        Assert.That(beef.CurrentFood, Is.SameAs(cutBeef));
        Assert.That(total.text, Does.Contain("150g"));
        Drop(beef, bowl.Find("Image"));
        Assert.That(mix.interactable, Is.True);
        Click(mix);
        yield return null;

        var mixture = carrot.CurrentFood;
        Assert.That(mixture.Method, Is.EqualTo(CookingMethod.Blend));
        Assert.That(mixture.Ingredients, Is.EqualTo(new[] { cutCarrot, wholeEgg, cutBeef }));
        Assert.That(mixture.Amount, Is.EqualTo(300));
        Assert.That(egg.CurrentFood, Is.Null);
        Assert.That(beef.CurrentFood, Is.Null);
        Assert.That(mix.interactable, Is.False);
        Assert.That(contents.GetComponentsInChildren<Button>(), Is.Empty);
        Drop(carrot, bowl.Find("Image"));
        yield return null;
        Click(contents.GetComponentInChildren<Button>());
        Assert.That(carrot.CurrentFood, Is.SameAs(mixture));
        Assert.That(mix.interactable, Is.False);
        Drop(carrot, GameObject.Find("Pan").transform);
        Assert.That(carrot.CurrentFood.Method, Is.EqualTo(CookingMethod.Grill));
        Assert.That(carrot.CurrentFood.Ingredients[0], Is.SameAs(mixture));
    }

    private static GameObject Hit(PointerEventData pointer, Transform target)
    {
        pointer.position = RectTransformUtility.WorldToScreenPoint(null, target.position);
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);
        Assert.That(hits, Is.Not.Empty, target.name);
        return hits[0].gameObject;
    }

    private static void Drop(FoodView food, Transform target)
    {
        var pointer = new PointerEventData(EventSystem.current);
        pointer.pointerDrag = Hit(pointer, food.transform);
        Assert.That(pointer.pointerDrag, Is.SameAs(food.gameObject));
        ExecuteEvents.Execute(pointer.pointerDrag, pointer, ExecuteEvents.beginDragHandler);
        pointer.delta = RectTransformUtility.WorldToScreenPoint(null, target.position) - pointer.position;
        ExecuteEvents.Execute(pointer.pointerDrag, pointer, ExecuteEvents.dragHandler);
        ExecuteEvents.ExecuteHierarchy(Hit(pointer, target), pointer, ExecuteEvents.dropHandler);
        ExecuteEvents.Execute(pointer.pointerDrag, pointer, ExecuteEvents.endDragHandler);
    }

    private static void Click(Button button)
    {
        var pointer = new PointerEventData(EventSystem.current);
        ExecuteEvents.ExecuteHierarchy(Hit(pointer, button.transform), pointer, ExecuteEvents.pointerClickHandler);
    }
}
#endif

using UnityEngine;

[CreateAssetMenu(fileName = "NewDialogue", menuName = "KemoCooking/Dialogue")]
public sealed class DialogueData : ScriptableObject
{
    [SerializeField] private DialogueLine[] lines = System.Array.Empty<DialogueLine>();

    public DialogueLine[] Lines => lines;
}

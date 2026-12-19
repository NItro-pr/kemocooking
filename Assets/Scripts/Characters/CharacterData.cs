using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "KemoCooking/Character")]
public sealed class CharacterData : ScriptableObject
{
    [Serializable]
    private struct Expression
    {
        public ExpressionType type;
        public Sprite sprite;
    }

    [SerializeField] private string displayName;
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private Expression[] expressions = Array.Empty<Expression>();

    public string DisplayName => displayName;

    public Sprite GetSprite(ExpressionType type)
    {
        foreach (var expression in expressions)
        {
            if (expression.type == type && expression.sprite != null)
                return expression.sprite;
        }

        return defaultSprite;
    }
}

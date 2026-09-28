using UnityEngine;

[CreateAssetMenu(menuName = "FinalHome/Item", fileName = "NewItem")]
public class ItemDefinition : ScriptableObject
{
    [SerializeField] string displayName;
    [SerializeField] Sprite icon;

    public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;
    public Sprite Icon => icon;
}

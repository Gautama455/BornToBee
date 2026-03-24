using UnityEngine;

[CreateAssetMenu(fileName = "ColorData", menuName = "Game/ColorData")]
public class ColorData : ScriptableObject
{
    public Material OctarineMaterial;
    public Material BlueMaterial;
    public Material RedMaterial;
    public Material GreenMaterial;
    public Material YellowMaterial;
    public Material DisabledMaterial;

    [Header("Правильный цвет")]
    public PanelColor CorrectColor;
}

public enum PanelColor
{
    Octarine,
    Blue,
    Red,
    Green,
    Yellow,
    Disabled
}

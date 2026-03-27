using UnityEngine;

[System.Serializable]
public class DiceSkin
{
    public string skinName;

    [Header("Base Material (Bone, Fire, Ice...)")]
    public Material baseMaterial;

    [Header("Number Settings")]
    public Color numberColor = Color.white;
    public float glowStrength = 0f;
}
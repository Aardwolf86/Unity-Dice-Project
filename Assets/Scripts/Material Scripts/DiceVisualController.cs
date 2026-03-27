using UnityEngine;

public class DiceVisualController : MonoBehaviour
{
    [Header("Renderers")]
    public Renderer diceRenderer;

    [Header("Number Materials (by Dice Type)")]
    public Material d4Numbers;
    public Material d6Numbers;
    public Material d8Numbers;
    public Material d10Numbers;
    public Material d12Numbers;
    public Material d20Numbers;
    public Material percentileNumbers;

    [Header("Current Setup")]
    public DiceType diceType;
    public DiceSkin currentSkin;

    private MaterialPropertyBlock block;

    public enum DiceType
    {
        D4,
        D6,
        D8,
        D10,
        D12,
        D20,
        Percentile
    }

    void Awake()
    {
        block = new MaterialPropertyBlock();
    }

    void Start()
    {
        ApplyVisuals();
    }

    // MAIN FUNCTION
    public void ApplyVisuals()
    {
        if (diceRenderer == null || currentSkin == null)
        {
            Debug.LogWarning("Missing renderer or skin!");
            return;
        }

        // 1. Assign Materials (2 slots)
        Material[] mats = new Material[2];

        // Base material (element)
        mats[0] = currentSkin.baseMaterial;

        // Number material (based on dice type)
        mats[1] = GetNumberMaterial();

        diceRenderer.materials = mats;

        // 2. Apply Shader Properties (color + emission)
        diceRenderer.GetPropertyBlock(block, 1); // index 1 = number material

        block.SetColor("_NumberColor", currentSkin.numberColor);
        block.SetFloat("_NumberGlowStrength", currentSkin.glowStrength);

        diceRenderer.SetPropertyBlock(block, 1);
    }

    //  Get correct number material
    private Material GetNumberMaterial()
    {
        switch (diceType)
        {
            case DiceType.D4: return d4Numbers;
            case DiceType.D6: return d6Numbers;
            case DiceType.D8: return d8Numbers;
            case DiceType.D10: return d10Numbers;
            case DiceType.D12: return d12Numbers;
            case DiceType.D20: return d20Numbers;
            case DiceType.Percentile: return percentileNumbers;
        }

        return d6Numbers; // fallback
    }

    //  Change skin at runtime
    public void SetSkin(DiceSkin newSkin)
    {
        currentSkin = newSkin;
        ApplyVisuals();
    }
}

using TMPro;
using UnityEngine;

public static class UIReadability
{
    private static readonly Color TextColor = Color.white;
    private static readonly Color OutlineColor = new Color(0f, 0f, 0f, 0.9f);

    public static void Apply(TMP_Text text)
    {
        if (text == null)
            return;

        text.enableVertexGradient = false;
        text.color = TextColor;
        text.faceColor = TextColor;
        text.outlineColor = OutlineColor;
        text.outlineWidth = Mathf.Max(text.outlineWidth, 0.2f);
        text.overrideColorTags = true;

        Material material = text.fontMaterial;
        if (material != null)
        {
            if (material.HasProperty(ShaderUtilities.ID_FaceColor))
                material.SetColor(ShaderUtilities.ID_FaceColor, TextColor);

            if (material.HasProperty(ShaderUtilities.ID_OutlineColor))
                material.SetColor(ShaderUtilities.ID_OutlineColor, OutlineColor);

            if (material.HasProperty(ShaderUtilities.ID_OutlineWidth))
                material.SetFloat(ShaderUtilities.ID_OutlineWidth, Mathf.Max(text.outlineWidth, 0.2f));

            text.fontMaterial = material;
        }

        text.SetAllDirty();
        text.ForceMeshUpdate(true, true);
    }

    public static void ApplyIfDark(TMP_Text text)
    {
        if (text == null)
            return;

        Color color = text.color;
        float brightness = (color.r + color.g + color.b) / 3f;
        if (brightness <= 0.55f || text.faceColor.r + text.faceColor.g + text.faceColor.b <= 1.65f)
            Apply(text);
    }

    public static void ApplyAllIn(GameObject root)
    {
        if (root == null)
            return;

        TMP_Text[] texts = root.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text text in texts)
            Apply(text);
    }
}

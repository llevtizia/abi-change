// HERO-IG UI Kit · auto-applies 9-slice borders and UI import settings.
// Put this file in any folder named "Editor" inside Assets/.
// Sprites must live under a folder whose path contains "HERO-IG_UI_Kit".
// Files under "Sprites@2x" get borders x2 (set Image > Pixels Per Unit Multiplier = 2).
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class HeroIgSpritePostprocessor : AssetPostprocessor
{
    // Unity order: (left, bottom, right, top), in px at @1x
    static readonly Dictionary<string, Vector4> Borders = new Dictionary<string, Vector4>
    {
        { "spr_panel", new Vector4(32, 38, 32, 32) },
        { "spr_ribbon_indigo", new Vector4(56, 24, 24, 24) },
        { "spr_ribbon_coral", new Vector4(56, 24, 24, 24) },
        { "spr_btn_primary_n", new Vector4(24, 30, 24, 24) },
        { "spr_btn_primary_h", new Vector4(24, 30, 24, 24) },
        { "spr_btn_primary_p", new Vector4(24, 30, 24, 24) },
        { "spr_btn_primary_d", new Vector4(24, 30, 24, 24) },
        { "spr_btn_secondary_n", new Vector4(24, 30, 24, 24) },
        { "spr_btn_secondary_h", new Vector4(24, 30, 24, 24) },
        { "spr_btn_secondary_p", new Vector4(24, 30, 24, 24) },
        { "spr_btn_secondary_d", new Vector4(24, 30, 24, 24) },
        { "spr_slot", new Vector4(20, 20, 20, 20) },
        { "spr_slot_sel", new Vector4(20, 20, 20, 20) },
        { "spr_row", new Vector4(16, 16, 16, 16) },
        { "spr_row_sel", new Vector4(16, 16, 16, 16) },
        { "spr_pill", new Vector4(28, 28, 28, 28) },
        { "spr_tag", new Vector4(20, 20, 20, 20) },
        { "spr_bar_track", new Vector4(12, 12, 12, 12) },
        { "spr_bar_fill", new Vector4(12, 12, 12, 12) },
    };

    void OnPreprocessTexture()
    {
        string path = assetPath.Replace('\\', '/');
        if (!path.Contains("HERO-IG_UI_Kit")) return;

        var importer = (TextureImporter)assetImporter;
        string name = System.IO.Path.GetFileNameWithoutExtension(path);
        float scale = path.Contains("@2x") ? 2f : 1f;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.wrapMode = name == "spr_pattern" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;

        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);

        if (Borders.TryGetValue(name, out Vector4 b))
            importer.spriteBorder = b * scale;
    }
}

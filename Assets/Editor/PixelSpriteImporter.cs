using UnityEditor;
using UnityEngine;

// Resources/Characters 안의 PNG를 "처음 불러올 때만" 픽셀 아트용으로 설정
// (스프라이트, 16 PPU, Point 필터, 압축 없음)
// 이후 Inspector에서 바꾼 값(PPU, Sprite Mode 등)은 그대로 유지됨
public class PixelSpriteImporter : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith("Assets/Resources/Characters/"))
            return;

        // .meta 파일이 이미 있으면(= 한 번이라도 설정된 파일이면) 건드리지 않음
        if (!assetImporter.importSettingsMissing)
            return;

        var importer = (TextureImporter)assetImporter;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 16;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
    }
}

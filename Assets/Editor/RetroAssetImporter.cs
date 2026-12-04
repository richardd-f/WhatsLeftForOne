using UnityEditor;
using UnityEngine;

namespace BunkerEscape.Editor
{
    public sealed class RetroAssetImporter : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            string path = assetPath.Replace('\\', '/');
            var importer = (TextureImporter)assetImporter;

            if (path.StartsWith("Assets/UI/Sprites/"))
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                if (path.EndsWith("UI_ScrimGradient.png"))
                {
                    importer.filterMode = FilterMode.Bilinear;
                    importer.wrapMode = TextureWrapMode.Clamp;
                }
                else
                {
                    importer.filterMode = FilterMode.Point;
                }
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                if (path.EndsWith("UI_Panel.png"))
                {
                    importer.spriteBorder = new Vector4(3f, 3f, 3f, 3f);
                }
                else if (path.EndsWith("UI_YellowBorder.png"))
                {
                    importer.spriteBorder = new Vector4(4f, 4f, 4f, 4f);
                }
                return;
            }

            if (path.StartsWith("Assets/Textures/") || path.StartsWith("Assets/Models/HeroKits/"))
            {
                if (path.EndsWith("_Normal.png"))
                {
                    importer.textureType = TextureImporterType.NormalMap;
                }
                importer.filterMode = FilterMode.Point;
                importer.mipmapEnabled = false;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
            }
        }
    }
}

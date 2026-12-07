using System;
using System.Collections.Generic;
using System.IO;
using BunkerEscape.Core;
using BunkerEscape.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BunkerEscape.Editor
{
    public static class BunkerAssetFactory
    {
        public static void EnsureDirectories()
        {
            string[] dirs =
            {
                "Assets/Materials",
                "Assets/Settings",
                "Assets/Scenes",
                "Assets/UI/Sprites",
                "Assets/UI/RenderTextures"
            };
            foreach (string d in dirs)
            {
                string full = Path.Combine(Directory.GetCurrentDirectory(), d);
                if (!Directory.Exists(full)) Directory.CreateDirectory(full);
            }
            AssetDatabase.Refresh();
        }

        public static void ImportTmpEssentialsIfMissing()
        {
            if (!Directory.Exists("Assets/TextMesh Pro/Resources"))
            {
                TMPro.TMP_PackageResourceImporter.ImportResources(true, false, false);
                AssetDatabase.Refresh();
            }
        }

        public static Dictionary<string, Sprite> GenerateRetroSprites()
        {
            var sprites = new Dictionary<string, Sprite>();
            EnsureSolidSprite("UI_Panel", 16, 16, Color.white, new Color(0.55f, 0.58f, 0.56f, 1f), sprites);
            EnsureSolidSprite("UI_Flat", 8, 8, Color.white, Color.white, sprites);
            EnsureHorizontalGradientSprite("UI_ScrimGradient", 256, 8, new Color(0.043f, 0.051f, 0.055f, 1f), 0.88f, 0.44f, sprites);
            EnsureBorderSprite("UI_YellowBorder", 32, 32, 3, new Color(1f, 0.847f, 0.239f, 1f), sprites);
            EnsureDotSprite("UI_Dot", 16, sprites);
            EnsureRingSprite("UI_Ring", 64, 5, sprites);

            // Distinct pixelated inventory item icons (24x24)
            EnsureFuseIcon("Icon_RedFuse", new Color(0.84f, 0.22f, 0.18f, 1f), sprites);
            EnsureFuseIcon("Icon_YellowFuse", new Color(0.88f, 0.69f, 0.18f, 1f), sprites);
            EnsureFuseIcon("Icon_BlueFuse", new Color(0.22f, 0.50f, 0.88f, 1f), sprites);
            EnsureWheelIcon("Icon_Handwheel", new Color(0.75f, 0.28f, 0.20f, 1f), false, sprites);
            EnsurePinIcon("Icon_LockingPin", sprites);
            EnsureWheelIcon("Icon_RepairedWheel", new Color(0.38f, 0.72f, 0.34f, 1f), true, sprites);
            EnsurePaperIcon("Icon_PaperNote", sprites);
            EnsureUVFlashlightIcon("Icon_UVFlashlight", sprites);
            EnsureLadderIcon("Icon_SingleLadder", false, sprites);
            EnsureWireIcon("Icon_SteelWire", sprites);
            EnsureLadderIcon("Icon_DoubleLadder", true, sprites);

            AssetDatabase.Refresh();
            foreach (string key in new List<string>(sprites.Keys))
            {
                string path = $"Assets/UI/Sprites/{key}.png";
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                sprites[key] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }
            return sprites;
        }

        private static void EnsureSolidSprite(string name, int w, int h, Color fill, Color border, Dictionary<string, Sprite> map)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool isEdge = x == 0 || y == 0 || x == w - 1 || y == h - 1;
                    tex.SetPixel(x, y, isEdge ? border : fill);
                }
            }
            WritePng(name, tex, map);
        }

        private static void EnsureHorizontalGradientSprite(string name, int w, int h, Color tint, float maxAlpha, float solidEnd, Dictionary<string, Sprite> map)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float u = w > 1 ? x / (float)(w - 1) : 0f;
                    float alpha;
                    if (u <= solidEnd)
                    {
                        alpha = maxAlpha;
                    }
                    else
                    {
                        float t = Mathf.Clamp01((u - solidEnd) / Mathf.Max(0.0001f, 1f - solidEnd));
                        float smooth = t * t * (3f - 2f * t);
                        alpha = Mathf.Lerp(maxAlpha, 0f, smooth);
                    }
                    tex.SetPixel(x, y, new Color(tint.r, tint.g, tint.b, alpha));
                }
            }
            WritePng(name, tex, map);
        }

        private static void EnsureBorderSprite(string name, int w, int h, int thickness, Color borderColor, Dictionary<string, Sprite> map)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color glowEdge = new Color(borderColor.r, Mathf.Min(1f, borderColor.g * 0.92f), borderColor.b * 0.75f, 0.55f);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int dist = Mathf.Min(Mathf.Min(x, w - 1 - x), Mathf.Min(y, h - 1 - y));
                    if (dist < thickness)
                    {
                        tex.SetPixel(x, y, borderColor);
                    }
                    else if (dist == thickness)
                    {
                        tex.SetPixel(x, y, glowEdge);
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }
            WritePng(name, tex, map);
        }

        private static void EnsureDotSprite(string name, int size, Dictionary<string, Sprite> map)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float c = (size - 1) * 0.5f;
            float r = size * 0.42f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                    tex.SetPixel(x, y, d <= r ? Color.white : Color.clear);
                }
            }
            WritePng(name, tex, map);
        }

        private static void EnsureRingSprite(string name, int size, int thickness, Dictionary<string, Sprite> map)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float c = (size - 1) * 0.5f;
            float outer = size * 0.46f;
            float inner = outer - thickness;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                    tex.SetPixel(x, y, (d <= outer && d >= inner) ? Color.white : Color.clear);
                }
            }
            WritePng(name, tex, map);
        }

        private static void EnsureFuseIcon(string name, Color bandColor, Dictionary<string, Sprite> map)
        {
            int s = 24;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color brass = new Color(0.76f, 0.62f, 0.30f, 1f);
            Color glass = new Color(0.84f, 0.87f, 0.84f, 1f);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    Color c = Color.clear;
                    if (x >= 8 && x <= 15 && y >= 2 && y <= 21)
                    {
                        if (y <= 5 || y >= 18) c = brass;
                        else if (y >= 10 && y <= 13) c = bandColor;
                        else c = glass;
                    }
                    tex.SetPixel(x, y, c);
                }
            }
            WritePng(name, tex, map);
        }

        private static void EnsureWheelIcon(string name, Color rimColor, bool withPin, Dictionary<string, Sprite> map)
        {
            int s = 24;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            float cx = 11.5f, cy = 11.5f;
            Color steel = new Color(0.78f, 0.82f, 0.80f, 1f);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    bool ring = d <= 10.2f && d >= 6.8f;
                    bool spoke = (Mathf.Abs(x - cx) < 1.3f || Mathf.Abs(y - cy) < 1.3f) && d < 8f;
                    Color c = (ring || spoke) ? rimColor : Color.clear;
                    if (withPin && d <= 3.0f) c = steel;
                    if (withPin && Mathf.Abs(y - cy) < 1.4f && x >= 7 && x <= 16) c = steel;
                    tex.SetPixel(x, y, c);
                }
            }
            WritePng(name, tex, map);
        }

        private static void EnsurePinIcon(string name, Dictionary<string, Sprite> map)
        {
            int s = 24;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color steel = new Color(0.76f, 0.79f, 0.77f, 1f);
            Color tag = RetroPalette.AccentOchre;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    Color c = Color.clear;
                    bool shaft = y >= 10 && y <= 13 && x >= 3 && x <= 19;
                    bool tHead = x >= 17 && x <= 20 && y >= 6 && y <= 17;
                    bool ring = x >= 4 && x <= 6 && y >= 7 && y <= 9;
                    if (shaft || tHead) c = steel;
                    else if (ring) c = tag;
                    tex.SetPixel(x, y, c);
                }
            }
            WritePng(name, tex, map);
        }

        private static void EnsurePaperIcon(string name, Dictionary<string, Sprite> map)
        {
            int s = 24;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color sheet = new Color(0.84f, 0.78f, 0.62f, 1f);
            Color edge = new Color(0.46f, 0.42f, 0.32f, 1f);
            Color ink = new Color(0.18f, 0.16f, 0.14f, 1f);
            Color fold = new Color(0.68f, 0.62f, 0.48f, 1f);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    Color c = Color.clear;
                    if (x >= 4 && x <= 19 && y >= 2 && y <= 21)
                    {
                        bool topRightCut = x > 14 && y > 16 && (x - 14) + (y - 16) > 5;
                        if (!topRightCut)
                        {
                            bool isFold = x >= 14 && y >= 16 && (x - 14) + (y - 16) <= 5;
                            bool border = x == 4 || x == 19 || y == 2 || y == 21;
                            bool lineRow = (y == 14 || y == 10 || y == 6) && x >= 7 && x <= 16;
                            if (border) c = edge;
                            else if (isFold) c = fold;
                            else if (lineRow) c = ink;
                            else c = sheet;
                        }
                    }
                    tex.SetPixel(x, y, c);
                }
            }
            WritePng(name, tex, map);
        }

        private static void EnsureUVFlashlightIcon(string name, Dictionary<string, Sprite> map)
        {
            int s = 24;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color body = new Color(0.20f, 0.23f, 0.26f, 1f);
            Color head = new Color(0.36f, 0.38f, 0.44f, 1f);
            Color uvLens = new Color(0.64f, 0.34f, 1.00f, 1f);
            Color beam = new Color(0.54f, 0.28f, 0.96f, 0.45f);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    Color c = Color.clear;
                    int d = x + y;
                    int diff = Mathf.Abs(x - y);
                    if (d >= 8 && d <= 24 && diff <= 3) c = body;
                    if (d >= 23 && d <= 28 && diff <= 4) c = head;
                    if (d >= 27 && d <= 30 && diff <= 3) c = uvLens;
                    if (d >= 31 && diff <= 4) c = beam;
                    tex.SetPixel(x, y, c);
                }
            }
            WritePng(name, tex, map);
        }

        private static void EnsureLadderIcon(string name, bool doubleSided, Dictionary<string, Sprite> map)
        {
            int s = 24;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color alum = new Color(0.76f, 0.79f, 0.78f, 1f);
            Color wire = new Color(0.86f, 0.68f, 0.22f, 1f);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    Color c = Color.clear;
                    if (!doubleSided)
                    {
                        bool railL = x >= 6 && x <= 7 && y >= 2 && y <= 21;
                        bool railR = x >= 16 && x <= 17 && y >= 2 && y <= 21;
                        bool rung = (y == 5 || y == 10 || y == 15 || y == 20) && x >= 7 && x <= 16;
                        if (railL || railR || rung) c = alum;
                    }
                    else
                    {
                        int lx = Mathf.RoundToInt(4 + (y - 2) * 0.35f);
                        int rx = Mathf.RoundToInt(19 - (y - 2) * 0.35f);
                        bool legL = y >= 2 && y <= 21 && Mathf.Abs(x - lx) <= 1;
                        bool legR = y >= 2 && y <= 21 && Mathf.Abs(x - rx) <= 1;
                        bool brace = y == 10 && x >= 7 && x <= 16;
                        if (legL || legR || brace) c = alum;
                        if (y >= 19 && y <= 21 && x >= 10 && x <= 13) c = wire;
                    }
                    tex.SetPixel(x, y, c);
                }
            }
            WritePng(name, tex, map);
        }

        private static void EnsureWireIcon(string name, Dictionary<string, Sprite> map)
        {
            int s = 24;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Color metal = new Color(0.62f, 0.65f, 0.68f, 1f);
            Color tie = new Color(0.40f, 0.43f, 0.46f, 1f);
            float cx = 11.5f, cy = 11.5f;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    Color c = Color.clear;
                    if (d <= 9.5f && d >= 5.0f) c = d >= 7.2f ? metal : tie;
                    if (x >= 16 && x <= 21 && y >= 15 && y <= 17) c = metal;
                    tex.SetPixel(x, y, c);
                }
            }
            WritePng(name, tex, map);
        }

        private static void WritePng(string name, Texture2D tex, Dictionary<string, Sprite> map)
        {
            byte[] png = tex.EncodeToPNG();
            UnityEngine.Object.DestroyImmediate(tex);
            File.WriteAllBytes($"Assets/UI/Sprites/{name}.png", png);
            map[name] = null;
        }

        private static void GeneratePuzzleSignTextures()
        {
            Color paperBase = new Color(0.77f, 0.72f, 0.59f, 1f);
            Color paperDark = new Color(0.56f, 0.51f, 0.40f, 1f);
            Color inkBlack = new Color(0.09f, 0.10f, 0.10f, 1f);
            Color inkRust = new Color(0.54f, 0.15f, 0.12f, 1f);
            Color uvGlow = new Color(0.74f, 0.48f, 1.00f, 1f);
            Color uvFaint = new Color(0.52f, 0.30f, 0.88f, 1f);
            Color uvPaperBg = new Color(0.11f, 0.08f, 0.18f, 1f);
            Color uvPaperEdge = new Color(0.24f, 0.18f, 0.36f, 1f);
            Color metalBase = new Color(0.11f, 0.13f, 0.13f, 1f);
            Color metalEdge = new Color(0.24f, 0.28f, 0.28f, 1f);
            Color matBase = new Color(0.10f, 0.16f, 0.19f, 1f);
            Color matBorder = new Color(0.62f, 0.69f, 0.66f, 1f);
            Color goldInk = new Color(0.84f, 0.67f, 0.22f, 1f);
            Color chalkInk = new Color(0.87f, 0.86f, 0.80f, 1f);

            // 1A. Zone 1 UV Paper — Blank aged sheet glued onto Supply Shelf side (no visible ink)
            var tUvBlank = MakeGrainedTex(512, 512, paperBase, paperDark, 101);
            DrawOutlineRect(tUvBlank, 12, 12, 488, 488, 2, new Color(0.66f, 0.61f, 0.49f, 1f));
            SaveTexAsset("Assets/Textures/Tex_UVPaper_Blank.png", tUvBlank);

            // 1B. Zone 1 UV Paper — Transparent invisible ink overlay revealed under UV beam
            var tUvInk = new Texture2D(512, 512, TextureFormat.RGBA32, false);
            var clearPixels = new Color[512 * 512];
            tUvInk.SetPixels(clearPixels);
            DrawOutlineRect(tUvInk, 22, 22, 468, 468, 2, uvFaint);
            DrawPixelText(tUvInk, "AUXILIARY BUS LOG", 34, 464, 3, uvGlow);
            DrawPixelText(tUvInk, "BRING UP 10A TO 30A", 34, 398, 3, uvGlow);
            DrawPixelText(tUvInk, "HIGHER FIRST TRIPS", 34, 354, 3, uvFaint);
            DrawPixelText(tUvInk, "BAY ASSIGNMENT:", 34, 286, 3, uvGlow);
            DrawPixelText(tUvInk, "I   - REMAINDER", 34, 244, 3, uvGlow);
            DrawPixelText(tUvInk, "II  - PUMP MOTOR", 34, 204, 3, uvGlow);
            DrawPixelText(tUvInk, "III - COOLANT LINE", 34, 164, 3, uvGlow);
            DrawOutlineRect(tUvInk, 56, 56, 108, 76, 3, uvFaint);
            DrawPixelText(tUvInk, "I", 101, 106, 3, uvGlow);
            DrawOutlineRect(tUvInk, 202, 56, 108, 76, 3, uvFaint);
            DrawPixelText(tUvInk, "II", 238, 106, 3, uvGlow);
            DrawOutlineRect(tUvInk, 348, 56, 108, 76, 3, uvFaint);
            DrawPixelText(tUvInk, "III", 375, 106, 3, uvGlow);
            SaveTexAsset("Assets/Textures/Tex_UVPaper_UVInk.png", tUvInk);

            // 1C. Zone 1 UV Paper — Opaque UV-lit close-up view for NoteOverlay
            var tUvRevealed = MakeGrainedTex(512, 512, uvPaperBg, uvPaperEdge, 109);
            DrawOutlineRect(tUvRevealed, 18, 18, 476, 476, 3, uvFaint);
            DrawPixelText(tUvRevealed, "AUXILIARY BUS LOG", 34, 464, 3, uvGlow);
            DrawPixelText(tUvRevealed, "BRING UP 10A TO 30A", 34, 398, 3, uvGlow);
            DrawPixelText(tUvRevealed, "HIGHER FIRST TRIPS", 34, 354, 3, uvFaint);
            DrawPixelText(tUvRevealed, "BAY ASSIGNMENT:", 34, 286, 3, uvGlow);
            DrawPixelText(tUvRevealed, "I   - REMAINDER", 34, 244, 3, uvGlow);
            DrawPixelText(tUvRevealed, "II  - PUMP MOTOR", 34, 204, 3, uvGlow);
            DrawPixelText(tUvRevealed, "III - COOLANT LINE", 34, 164, 3, uvGlow);
            DrawOutlineRect(tUvRevealed, 56, 56, 108, 76, 3, uvFaint);
            DrawPixelText(tUvRevealed, "I", 101, 106, 3, uvGlow);
            DrawOutlineRect(tUvRevealed, 202, 56, 108, 76, 3, uvFaint);
            DrawPixelText(tUvRevealed, "II", 238, 106, 3, uvGlow);
            DrawOutlineRect(tUvRevealed, 348, 56, 108, 76, 3, uvFaint);
            DrawPixelText(tUvRevealed, "III", 375, 106, 3, uvGlow);
            SaveTexAsset("Assets/Textures/Tex_UVPaper_Revealed.png", tUvRevealed);

            // Keep legacy Notice filenames in sync (realistic bunker note text without game-UI prompts)
            var tNoticeFront = MakeGrainedTex(512, 512, paperBase, paperDark, 101);
            DrawOutlineRect(tNoticeFront, 12, 12, 488, 488, 3, paperDark);
            DrawPixelText(tNoticeFront, "AUXILIARY BUS LOG", 28, 466, 3, inkBlack);
            DrawPixelText(tNoticeFront, "BRING UP 10A TO 30A", 28, 394, 3, inkBlack);
            DrawPixelText(tNoticeFront, "HIGHER FIRST TRIPS", 28, 350, 3, inkRust);
            DrawPixelText(tNoticeFront, "SWITCH LEVER LAST.", 28, 286, 3, inkBlack);
            SaveTexAsset("Assets/Textures/Tex_Sign_PowerNotice.png", tNoticeFront);

            var tNoticeBack = MakeGrainedTex(512, 512, paperBase, paperDark, 109);
            DrawOutlineRect(tNoticeBack, 12, 12, 488, 488, 3, paperDark);
            DrawPixelText(tNoticeBack, "BAY ASSIGNMENT", 28, 466, 3, inkBlack);
            DrawPixelText(tNoticeBack, "I   - REMAINDER", 28, 364, 3, inkBlack);
            DrawPixelText(tNoticeBack, "II  - PUMP MOTOR", 28, 324, 3, inkBlack);
            DrawPixelText(tNoticeBack, "III - COOLANT LINE", 28, 284, 3, inkBlack);
            DrawOutlineRect(tNoticeBack, 56, 86, 108, 84, 3, inkBlack);
            DrawPixelText(tNoticeBack, "I", 101, 140, 3, inkBlack);
            DrawOutlineRect(tNoticeBack, 202, 86, 108, 84, 3, inkBlack);
            DrawPixelText(tNoticeBack, "II", 238, 140, 3, inkBlack);
            DrawOutlineRect(tNoticeBack, 348, 86, 108, 84, 3, inkBlack);
            DrawPixelText(tNoticeBack, "III", 375, 140, 3, inkBlack);
            SaveTexAsset("Assets/Textures/Tex_Sign_PowerNotice_Back.png", tNoticeBack);

            // 2A. Zone 3 Shift Log Clipboard — FRONT (512x512, authentic maintenance memo)
            var tClipFront = MakeGrainedTex(512, 512, paperBase, paperDark, 202);
            DrawOutlineRect(tClipFront, 12, 12, 488, 488, 3, paperDark);
            DrawPixelText(tClipFront, "MAINTENANCE SHIFT #19", 28, 466, 3, inkBlack);
            DrawPixelText(tClipFront, "GATE C LOCK CHANGED", 28, 404, 3, inkRust);
            DrawPixelText(tClipFront, "OLD WALL CODE LEAKED.", 28, 336, 3, inkBlack);
            DrawPixelText(tClipFront, "SET NEW COMBINATION", 28, 296, 3, inkBlack);
            DrawPixelText(tClipFront, "FROM COOLING PIPES", 28, 256, 3, inkBlack);
            DrawPixelText(tClipFront, "AND PUMP CHAMBER.", 28, 216, 3, inkBlack);
            SaveTexAsset("Assets/Textures/Tex_Sign_ClipboardNote.png", tClipFront);

            // 2B. Zone 3 Shift Log Clipboard — BACK (512x512)
            var tClipBack = MakeGrainedTex(512, 512, paperBase, paperDark, 209);
            DrawOutlineRect(tClipBack, 12, 12, 488, 488, 3, paperDark);
            DrawPixelText(tClipBack, "GATE C COMBINATION", 28, 466, 3, inkBlack);
            DrawPixelText(tClipBack, "1ST: BLUE - YELLOW", 28, 354, 3, inkBlack);
            DrawPixelText(tClipBack, "2ND: RED + RED", 28, 294, 3, inkBlack);
            DrawPixelText(tClipBack, "3RD: PUMP GAUGES", 28, 234, 3, inkBlack);
            SaveTexAsset("Assets/Textures/Tex_Sign_ClipboardNote_Back.png", tClipBack);

            // 3. Zone 4 Hatch Plaque (256x128 dark engraved metal)
            var tPlaque = MakeGrainedTex(256, 128, metalBase, metalEdge, 303);
            DrawOutlineRect(tPlaque, 6, 6, 244, 116, 2, goldInk);
            DrawPixelText(tPlaque, "HATCH OUT OF SVC", 16, 104, 2, goldInk);
            DrawPixelText(tPlaque, "SPINDLE SHEARED", 16, 68, 2, chalkInk);
            DrawPixelText(tPlaque, "PIN WHEEL BORE", 16, 36, 2, chalkInk);
            SaveTexAsset("Assets/Textures/Tex_Sign_HatchPlaque.png", tPlaque);

            // 4. Zone 4 Workbench Blueprint Mat (256x192)
            var tMat = MakeGrainedTex(256, 192, matBase, metalBase, 404);
            DrawOutlineRect(tMat, 8, 8, 240, 176, 2, matBorder);
            DrawPixelText(tMat, "ASSY BENCH #04", 16, 166, 2, goldInk);
            DrawPixelText(tMat, "SPINDLE COUPLING", 16, 134, 2, chalkInk);
            DrawPixelText(tMat, "[O] + [=] > LOCK", 16, 94, 2, goldInk);
            DrawOutlineRect(tMat, 36, 24, 48, 42, 2, inkRust);
            DrawOutlineRect(tMat, 110, 38, 44, 14, 2, chalkInk);
            DrawOutlineRect(tMat, 180, 24, 48, 42, 2, new Color(0.38f, 0.72f, 0.34f, 1f));
            SaveTexAsset("Assets/Textures/Tex_Sign_WorkbenchMat.png", tMat);

            // 5. Zone 2 Weathered Floor Stain Clue: 2 bars (left), 3 bars (center), 1 bar (right) when facing Door B
            var tStain = new Texture2D(512, 256, TextureFormat.RGBA32, false);
            tStain.SetPixels(new Color[512 * 256]);
            var stainRng = new System.Random(512);
            // Left column: 2 bar stain shapes
            DrawStainBar(tStain, 60, 48, 108, 32, stainRng);
            DrawStainBar(tStain, 60, 104, 108, 32, stainRng);
            // Center column: 3 bar stain shapes
            DrawStainBar(tStain, 202, 48, 108, 32, stainRng);
            DrawStainBar(tStain, 202, 104, 108, 32, stainRng);
            DrawStainBar(tStain, 202, 160, 108, 32, stainRng);
            // Right column: 1 bar stain shape
            DrawStainBar(tStain, 344, 48, 108, 32, stainRng);
            SaveTexAsset("Assets/Textures/Tex_Z2_FloorStainClue.png", tStain);

            GenerateZone3UvTextures();

            AssetDatabase.Refresh();
            AssetDatabase.ImportAsset("Assets/Textures/Tex_UVPaper_Blank.png", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/Textures/Tex_UVPaper_UVInk.png", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/Textures/Tex_UVPaper_Revealed.png", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/Textures/Tex_Sign_PowerNotice.png", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/Textures/Tex_Sign_PowerNotice_Back.png", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/Textures/Tex_Sign_ClipboardNote.png", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/Textures/Tex_Sign_ClipboardNote_Back.png", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/Textures/Tex_Sign_HatchPlaque.png", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/Textures/Tex_Sign_WorkbenchMat.png", ImportAssetOptions.ForceUpdate);
            AssetDatabase.ImportAsset("Assets/Textures/Tex_Z2_FloorStainClue.png", ImportAssetOptions.ForceUpdate);
            ReimportZone3UvTextures();
        }

        private static void GenerateZone3UvTextures()
        {
            Color uvGlow = new Color(0.74f, 0.48f, 1.00f, 1f);
            Color uvFaint = new Color(0.52f, 0.30f, 0.88f, 1f);
            Color uvPaperBg = new Color(0.11f, 0.08f, 0.18f, 1f);
            Color uvPaperEdge = new Color(0.24f, 0.18f, 0.36f, 1f);

            // Color-only wall plates (Blue=7, Red=4, Yellow=1) with NO baked-in digit
            void SaveColorOnlyStencil(string path, Color stripeCol, int seed)
            {
                var tex = MakeGrainedTex(128, 128, new Color(0.18f, 0.19f, 0.19f, 1f), new Color(0.12f, 0.13f, 0.13f, 1f), seed);
                for (int y = 0; y < 128; y++)
                {
                    bool isSeam = y == 24 || y == 58 || y == 92;
                    bool isStripe = y >= 104 && y <= 120;
                    if (!isSeam && !isStripe) continue;
                    for (int x = 0; x < 128; x++)
                    {
                        tex.SetPixel(x, y, isStripe ? stripeCol : new Color(0.10f, 0.11f, 0.11f, 1f));
                    }
                }
                SaveTexAsset(path, tex);
            }

            SaveColorOnlyStencil("Assets/Textures/Tex_Sign_Stencil_7.png", new Color(0.14f, 0.30f, 0.62f, 1f), 701);
            SaveColorOnlyStencil("Assets/Textures/Tex_Sign_Stencil_4.png", new Color(0.60f, 0.11f, 0.08f, 1f), 702);
            SaveColorOnlyStencil("Assets/Textures/Tex_Sign_Stencil_1.png", new Color(0.68f, 0.54f, 0.06f, 1f), 703);

            // Transparent RGBA UV-ink digits for the 3 wall plates
            void SaveStencilUvInk(string path, string digit)
            {
                var tex = new Texture2D(128, 128, TextureFormat.RGBA32, false);
                tex.SetPixels(new Color[128 * 128]);
                DrawPixelText(tex, digit, 36, 88, 11, uvGlow);
                SaveTexAsset(path, tex);
            }

            SaveStencilUvInk("Assets/Textures/Tex_Stencil_7_UVInk.png", "7");
            SaveStencilUvInk("Assets/Textures/Tex_Stencil_4_UVInk.png", "4");
            SaveStencilUvInk("Assets/Textures/Tex_Stencil_1_UVInk.png", "1");

            // Zone 3 Clipboard 3D transparent UV ink overlay
            var tClipInk = new Texture2D(512, 512, TextureFormat.RGBA32, false);
            tClipInk.SetPixels(new Color[512 * 512]);
            DrawOutlineRect(tClipInk, 22, 22, 468, 468, 2, uvFaint);
            DrawPixelText(tClipInk, "MAINTENANCE SHIFT #19", 28, 456, 3, uvGlow);
            DrawPixelText(tClipInk, "GATE C LOCK CHANGED", 28, 396, 3, uvGlow);
            DrawPixelText(tClipInk, "OLD WALL CODE LEAKED.", 28, 330, 3, uvFaint);
            DrawPixelText(tClipInk, "SET NEW COMBINATION", 28, 286, 3, uvGlow);
            DrawPixelText(tClipInk, "FROM COOLING PIPES", 28, 242, 3, uvGlow);
            DrawPixelText(tClipInk, "AND PUMP CHAMBER.", 28, 198, 3, uvGlow);
            SaveTexAsset("Assets/Textures/Tex_Z3Clipboard_UVInk.png", tClipInk);

            // Zone 3 Clipboard NoteOverlay UV-lit Front & Back pages
            var tClipFront = MakeGrainedTex(512, 512, uvPaperBg, uvPaperEdge, 202);
            DrawOutlineRect(tClipFront, 18, 18, 476, 476, 3, uvFaint);
            DrawPixelText(tClipFront, "MAINTENANCE SHIFT #19", 28, 462, 3, uvGlow);
            DrawPixelText(tClipFront, "GATE C LOCK CHANGED", 28, 400, 3, uvGlow);
            DrawPixelText(tClipFront, "OLD WALL CODE LEAKED.", 28, 332, 3, uvFaint);
            DrawPixelText(tClipFront, "SET NEW COMBINATION", 28, 288, 3, uvGlow);
            DrawPixelText(tClipFront, "FROM COOLING PIPES", 28, 244, 3, uvGlow);
            DrawPixelText(tClipFront, "AND PUMP CHAMBER.", 28, 200, 3, uvGlow);
            SaveTexAsset("Assets/Textures/Tex_Z3Clipboard_Revealed_Front.png", tClipFront);

            var tClipBack = MakeGrainedTex(512, 512, uvPaperBg, uvPaperEdge, 209);
            DrawOutlineRect(tClipBack, 18, 18, 476, 476, 3, uvFaint);
            DrawPixelText(tClipBack, "GATE C COMBINATION", 28, 462, 3, uvGlow);
            DrawPixelText(tClipBack, "1ST: BLUE - YELLOW", 28, 350, 3, uvGlow);
            DrawPixelText(tClipBack, "2ND: RED + RED", 28, 290, 3, uvGlow);
            DrawPixelText(tClipBack, "3RD: PUMP GAUGES", 28, 230, 3, uvGlow);
            SaveTexAsset("Assets/Textures/Tex_Z3Clipboard_Revealed_Back.png", tClipBack);
        }

        private static void ReimportZone3UvTextures()
        {
            string[] opaque = {
                "Assets/Textures/Tex_Sign_Stencil_7.png",
                "Assets/Textures/Tex_Sign_Stencil_4.png",
                "Assets/Textures/Tex_Sign_Stencil_1.png",
                "Assets/Textures/Tex_Z3Clipboard_Revealed_Front.png",
                "Assets/Textures/Tex_Z3Clipboard_Revealed_Back.png"
            };
            foreach (var p in opaque) AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate);

            string[] transparent = {
                "Assets/Textures/Tex_Stencil_7_UVInk.png",
                "Assets/Textures/Tex_Stencil_4_UVInk.png",
                "Assets/Textures/Tex_Stencil_1_UVInk.png",
                "Assets/Textures/Tex_Z3Clipboard_UVInk.png"
            };
            foreach (var p in transparent)
            {
                AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate);
                if (AssetImporter.GetAtPath(p) is TextureImporter ti)
                {
                    ti.alphaIsTransparency = true;
                    ti.wrapMode = TextureWrapMode.Clamp;
                    ti.SaveAndReimport();
                }
            }
        }

        public static Dictionary<string, Material> GenerateZone3UvTexturesAndMaterials()
        {
            GenerateZone3UvTextures();
            AssetDatabase.Refresh();
            ReimportZone3UvTextures();

            Shader lit = Shader.Find("Universal Render Pipeline/Lit")
                ?? GraphicsSettings.currentRenderPipeline?.defaultMaterial?.shader;
            var dict = new Dictionary<string, Material>
            {
                ["Stencil7"] = MakeTexMat(lit, "M_Stencil7", "Assets/Textures/Tex_Sign_Stencil_7.png", 0f, 0.2f),
                ["Stencil4"] = MakeTexMat(lit, "M_Stencil4", "Assets/Textures/Tex_Sign_Stencil_4.png", 0f, 0.2f),
                ["Stencil1"] = MakeTexMat(lit, "M_Stencil1", "Assets/Textures/Tex_Sign_Stencil_1.png", 0f, 0.2f),
                ["Stencil7UVInk"] = MakeUvInkMat(lit, "M_Stencil7_UVInk", "Assets/Textures/Tex_Stencil_7_UVInk.png"),
                ["Stencil4UVInk"] = MakeUvInkMat(lit, "M_Stencil4_UVInk", "Assets/Textures/Tex_Stencil_4_UVInk.png"),
                ["Stencil1UVInk"] = MakeUvInkMat(lit, "M_Stencil1_UVInk", "Assets/Textures/Tex_Stencil_1_UVInk.png"),
                ["Z3ClipboardUVInk"] = MakeUvInkMat(lit, "M_Z3Clipboard_UVInk", "Assets/Textures/Tex_Z3Clipboard_UVInk.png")
            };
            AssetDatabase.SaveAssets();
            return dict;
        }

        private static void DrawStainBar(Texture2D tex, int x, int y, int w, int h, System.Random rng)
        {
            Color coreCol = new Color(0.72f, 0.44f, 0.16f, 0.94f);
            Color rimCol = new Color(0.36f, 0.18f, 0.08f, 0.88f);
            float cx = x + w * 0.5f;
            float cy = y + h * 0.5f;
            for (int py = y - 6; py < y + h + 6; py++)
            {
                for (int px = x - 6; px < x + w + 6; px++)
                {
                    if (px < 0 || py < 0 || px >= tex.width || py >= tex.height) continue;
                    float nx = Mathf.Abs(px - cx) / (w * 0.5f);
                    float ny = Mathf.Abs(py - cy) / (h * 0.5f);
                    float wobble = ((float)rng.NextDouble() - 0.5f) * 0.24f;
                    float dist = Mathf.Max(nx, ny) + wobble;
                    if (dist <= 1.0f)
                    {
                        float rimFactor = Mathf.SmoothStep(0.70f, 1.0f, dist);
                        Color c = Color.Lerp(coreCol, rimCol, rimFactor);
                        c.a *= Mathf.Clamp01(1.12f - dist * 0.35f);
                        tex.SetPixel(px, py, c);
                    }
                }
            }
        }

        private static Texture2D MakeGrainedTex(int w, int h, Color main, Color borderTint, int seed)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var rng = new System.Random(seed);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool frame = x < 8 || y < 8 || x >= w - 8 || y >= h - 8;
                    float jitter = ((float)rng.NextDouble() - 0.5f) * 0.05f;
                    Color baseCol = frame ? Color.Lerp(main, borderTint, 0.55f) : main;
                    tex.SetPixel(x, y, new Color(
                        Mathf.Clamp01(baseCol.r + jitter),
                        Mathf.Clamp01(baseCol.g + jitter),
                        Mathf.Clamp01(baseCol.b + jitter), 1f));
                }
            }
            return tex;
        }

        private static void DrawOutlineRect(Texture2D tex, int x, int y, int w, int h, int thickness, Color col)
        {
            for (int py = y; py < y + h; py++)
            {
                for (int px = x; px < x + w; px++)
                {
                    if (px < 0 || py < 0 || px >= tex.width || py >= tex.height) continue;
                    bool edge = (px - x) < thickness || (x + w - 1 - px) < thickness ||
                                (py - y) < thickness || (y + h - 1 - py) < thickness;
                    if (edge) tex.SetPixel(px, py, col);
                }
            }
        }

        private static void SaveTexAsset(string path, Texture2D tex)
        {
            byte[] png = tex.EncodeToPNG();
            UnityEngine.Object.DestroyImmediate(tex);
            File.WriteAllBytes(path, png);
        }

        private static readonly Dictionary<char, string[]> Font5x7 = new Dictionary<char, string[]>
        {
            ['A'] = new[] { ".###.", "#...#", "#...#", "#####", "#...#", "#...#", "#...#" },
            ['B'] = new[] { "####.", "#...#", "#...#", "####.", "#...#", "#...#", "####." },
            ['C'] = new[] { ".####", "#....", "#....", "#....", "#....", "#....", ".####" },
            ['D'] = new[] { "####.", "#...#", "#...#", "#...#", "#...#", "#...#", "####." },
            ['E'] = new[] { "#####", "#....", "#....", "####.", "#....", "#....", "#####" },
            ['F'] = new[] { "#####", "#....", "#....", "####.", "#....", "#....", "#...." },
            ['G'] = new[] { ".####", "#....", "#....", "#.###", "#...#", "#...#", ".####" },
            ['H'] = new[] { "#...#", "#...#", "#...#", "#####", "#...#", "#...#", "#...#" },
            ['I'] = new[] { "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "#####" },
            ['J'] = new[] { "..###", "...#.", "...#.", "...#.", "#..#.", "#..#.", ".##.." },
            ['K'] = new[] { "#...#", "#..#.", "#.#..", "##...", "#.#..", "#..#.", "#...#" },
            ['L'] = new[] { "#....", "#....", "#....", "#....", "#....", "#....", "#####" },
            ['M'] = new[] { "#...#", "##.##", "#.#.#", "#...#", "#...#", "#...#", "#...#" },
            ['N'] = new[] { "#...#", "##..#", "#.#.#", "#..##", "#...#", "#...#", "#...#" },
            ['O'] = new[] { ".###.", "#...#", "#...#", "#...#", "#...#", "#...#", ".###." },
            ['P'] = new[] { "####.", "#...#", "#...#", "####.", "#....", "#....", "#...." },
            ['Q'] = new[] { ".###.", "#...#", "#...#", "#...#", "#.#.#", "#..#.", ".##.#" },
            ['R'] = new[] { "####.", "#...#", "#...#", "####.", "#.#..", "#..#.", "#...#" },
            ['S'] = new[] { ".####", "#....", "#....", ".###.", "....#", "....#", "####." },
            ['T'] = new[] { "#####", "..#..", "..#..", "..#..", "..#..", "..#..", "..#.." },
            ['U'] = new[] { "#...#", "#...#", "#...#", "#...#", "#...#", "#...#", ".###." },
            ['V'] = new[] { "#...#", "#...#", "#...#", "#...#", ".#.#.", ".#.#.", "..#.." },
            ['W'] = new[] { "#...#", "#...#", "#...#", "#...#", "#.#.#", "##.##", "#...#" },
            ['X'] = new[] { "#...#", ".#.#.", "..#..", "..#..", "..#..", ".#.#.", "#...#" },
            ['Y'] = new[] { "#...#", ".#.#.", "..#..", "..#..", "..#..", "..#..", "..#.." },
            ['Z'] = new[] { "#####", "....#", "...#.", "..#..", ".#...", "#....", "#####" },
            ['0'] = new[] { ".###.", "#..##", "#.#.#", "#.#.#", "##..#", "#...#", ".###." },
            ['1'] = new[] { "..#..", ".##..", "..#..", "..#..", "..#..", "..#..", ".###." },
            ['2'] = new[] { ".###.", "#...#", "....#", "..##.", ".#...", "#....", "#####" },
            ['3'] = new[] { "####.", "....#", "....#", ".###.", "....#", "....#", "####." },
            ['4'] = new[] { "#...#", "#...#", "#...#", "#####", "....#", "....#", "....#" },
            ['5'] = new[] { "#####", "#....", "####.", "....#", "....#", "#...#", ".###." },
            ['6'] = new[] { ".###.", "#....", "#....", "####.", "#...#", "#...#", ".###." },
            ['7'] = new[] { "#####", "....#", "...#.", "..#..", ".#...", ".#...", ".#..." },
            ['8'] = new[] { ".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###." },
            ['9'] = new[] { ".###.", "#...#", "#...#", ".####", "....#", "....#", "####." },
            ['.'] = new[] { ".....", ".....", ".....", ".....", ".....", "..#..", "..#.." },
            [','] = new[] { ".....", ".....", ".....", ".....", "..#..", "..#..", ".#..." },
            ['('] = new[] { "...#.", "..#..", ".#...", ".#...", ".#...", "..#..", "...#." },
            [')'] = new[] { ".#...", "..#..", "...#.", "...#.", "...#.", "..#..", ".#..." },
            ['<'] = new[] { "...#.", "..#..", ".#...", "#....", ".#...", "..#..", "...#." },
            [':'] = new[] { ".....", "..#..", "..#..", ".....", "..#..", "..#..", "....." },
            ['>'] = new[] { ".#...", "..#..", "...#.", "....#", "...#.", "..#..", ".#..." },
            ['='] = new[] { ".....", ".....", "#####", ".....", "#####", ".....", "....." },
            ['+'] = new[] { ".....", "..#..", "..#..", "#####", "..#..", "..#..", "....." },
            ['-'] = new[] { ".....", ".....", ".....", "#####", ".....", ".....", "....." },
            ['#'] = new[] { ".#.#.", "#####", ".#.#.", ".#.#.", "#####", ".#.#.", "....." },
            ['['] = new[] { ".###.", ".#...", ".#...", ".#...", ".#...", ".#...", ".###." },
            [']'] = new[] { ".###.", "...#.", "...#.", "...#.", "...#.", "...#.", ".###." },
            ['/'] = new[] { "....#", "...#.", "...#.", "..#..", ".#...", ".#...", "#...." },
            [' '] = new[] { ".....", ".....", ".....", ".....", ".....", ".....", "....." }
        };

        private static void DrawPixelText(Texture2D tex, string text, int startX, int topY, int scale, Color col)
        {
            if (string.IsNullOrEmpty(text)) return;
            string upper = text.ToUpperInvariant();
            for (int i = 0; i < upper.Length; i++)
            {
                if (!Font5x7.TryGetValue(upper[i], out string[] rows)) continue;
                int cx = startX + i * 6 * scale;
                for (int r = 0; r < 7; r++)
                {
                    string row = rows[r];
                    for (int c = 0; c < 5; c++)
                    {
                        if (row[c] != '#') continue;
                        for (int dy = 0; dy < scale; dy++)
                        {
                            for (int dx = 0; dx < scale; dx++)
                            {
                                int px = cx + c * scale + dx;
                                int py = topY - r * scale - dy;
                                if (px >= 0 && px < tex.width && py >= 0 && py < tex.height)
                                {
                                    tex.SetPixel(px, py, col);
                                }
                            }
                        }
                    }
                }
            }
        }

        public static Dictionary<string, Material> CreateMaterials()
        {
            GeneratePuzzleSignTextures();

            Shader lit = Shader.Find("Universal Render Pipeline/Lit")
                ?? GraphicsSettings.currentRenderPipeline?.defaultMaterial?.shader;
            if (lit == null) throw new InvalidOperationException("URP Lit shader not found.");

            var mats = new Dictionary<string, Material>();

            mats["ConcreteWet"] = MakeTexMat(lit, "M_ConcreteWet", "Assets/Textures/Tex_Concrete_Wet_BaseColor.png", 0.1f, 0.25f);
            mats["ConcreteHazard"] = MakeTexMat(lit, "M_ConcreteHazard", "Assets/Textures/Tex_Concrete_Hazard_BaseColor.png", 0.1f, 0.25f);
            mats["SteelDark"] = MakeTexMat(lit, "M_SteelDark", "Assets/Textures/Tex_Steel_BunkerDark_BaseColor.png", 0.65f, 0.35f);
            mats["SteelGrate"] = MakeTexMat(lit, "M_SteelGrate", "Assets/Textures/Tex_Steel_Grate_BaseColor.png", 0.75f, 0.4f);
            mats["SteelOlive"] = MakeTexMat(lit, "M_SteelOlive", "Assets/Textures/Tex_Steel_PaintedOlive_BaseColor.png", 0.45f, 0.38f);
            mats["SteelRed"] = MakeTexMat(lit, "M_SteelRed", "Assets/Textures/Tex_Steel_RedEnamel_BaseColor.png", 0.45f, 0.42f);
            mats["PipeBlue"] = MakeTexMat(lit, "M_PipeBlue", "Assets/Textures/Tex_Steel_BluePipe_BaseColor.png", 0.4f, 0.4f);
            mats["PipeYellow"] = MakeTexMat(lit, "M_PipeYellow", "Assets/Textures/Tex_Steel_YellowPipe_BaseColor.png", 0.4f, 0.4f);
            mats["WoodWorkbench"] = MakeTexMat(lit, "M_WoodWorkbench", "Assets/Textures/Tex_Wood_Workbench_BaseColor.png", 0.05f, 0.3f);
            mats["RubberBlack"] = MakeTexMat(lit, "M_RubberBlack", "Assets/Textures/Tex_Rubber_Black_BaseColor.png", 0f, 0.15f);
            mats["WireMesh"] = MakeCutoutMat(lit, "M_WireMesh", "Assets/Textures/Tex_WireMesh_Gate_BaseColor.png");
            mats["FirstAid"] = MakeTexMat(lit, "M_FirstAid", "Assets/Textures/Tex_FirstAid_White_BaseColor.png", 0.1f, 0.35f);
            mats["BandageCloth"] = MakeTexMat(lit, "M_BandageCloth", "Assets/Textures/Tex_Bandage_Cloth_BaseColor.png", 0f, 0.1f);
            mats["SignNotice"] = MakeTexMat(lit, "M_SignNotice", "Assets/Textures/Tex_Sign_PowerNotice.png", 0f, 0.2f);
            mats["UVPaperBlank"] = MakeTexMat(lit, "M_UVPaperBlank", "Assets/Textures/Tex_UVPaper_Blank.png", 0f, 0.1f);
            mats["UVPaperInk"] = MakeUvInkMat(lit, "M_UVPaperInk", "Assets/Textures/Tex_UVPaper_UVInk.png");
            mats["Z3ClipboardUVInk"] = MakeUvInkMat(lit, "M_Z3Clipboard_UVInk", "Assets/Textures/Tex_Z3Clipboard_UVInk.png");

            mats["SignClipboard"] = MakeTexMat(lit, "M_SignClipboard", "Assets/Textures/Tex_Sign_ClipboardNote.png", 0f, 0.2f);
            mats["SignPlaque"] = MakeTexMat(lit, "M_SignPlaque", "Assets/Textures/Tex_Sign_HatchPlaque.png", 0.5f, 0.3f);
            mats["SignGauge"] = MakeTexMat(lit, "M_SignGauge", "Assets/Textures/Tex_Sign_PressureGauge.png", 0f, 0.3f);
            mats["SignWorkbenchMat"] = MakeTexMat(lit, "M_SignWorkbenchMat", "Assets/Textures/Tex_Sign_WorkbenchMat.png", 0f, 0.2f);
            mats["SignDial"] = MakeTexMat(lit, "M_SignDial", "Assets/Textures/Tex_Sign_DialDigits.png", 0.2f, 0.3f);
            mats["Stencil1"] = MakeTexMat(lit, "M_Stencil1", "Assets/Textures/Tex_Sign_Stencil_1.png", 0f, 0.2f);
            mats["Stencil4"] = MakeTexMat(lit, "M_Stencil4", "Assets/Textures/Tex_Sign_Stencil_4.png", 0f, 0.2f);
            mats["Stencil7"] = MakeTexMat(lit, "M_Stencil7", "Assets/Textures/Tex_Sign_Stencil_7.png", 0f, 0.2f);
            mats["Stencil1UVInk"] = MakeUvInkMat(lit, "M_Stencil1_UVInk", "Assets/Textures/Tex_Stencil_1_UVInk.png");
            mats["Stencil4UVInk"] = MakeUvInkMat(lit, "M_Stencil4_UVInk", "Assets/Textures/Tex_Stencil_4_UVInk.png");
            mats["Stencil7UVInk"] = MakeUvInkMat(lit, "M_Stencil7_UVInk", "Assets/Textures/Tex_Stencil_7_UVInk.png");
            mats["CharFather"] = MakeTexMat(lit, "M_CharFather", "Assets/Textures/Tex_Char_Father.png", 0f, 0.22f);
            mats["CharMother"] = MakeTexMat(lit, "M_CharMother", "Assets/Textures/Tex_Char_Mother.png", 0f, 0.22f);
            mats["CharDaughter"] = MakeTexMat(lit, "M_CharDaughter", "Assets/Textures/Tex_Char_Daughter.png", 0f, 0.22f);
            mats["MeadowTurf"] = MakeTexMat(lit, "M_MeadowTurf", "Assets/Textures/Tex_Meadow_Turf.png", 0f, 0.1f);
            mats["MeadowBark"] = MakeTexMat(lit, "M_MeadowBark", "Assets/Textures/Tex_Meadow_Bark.png", 0f, 0.1f);
            mats["MeadowCanopy"] = MakeTexMat(lit, "M_MeadowCanopy", "Assets/Textures/Tex_Meadow_Canopy.png", 0f, 0.15f);
            mats["MeadowGrass"] = MakeCutoutMat(lit, "M_MeadowGrass", "Assets/Textures/Tex_Meadow_GrassBlade.png");
            mats["MeadowFlower"] = MakeCutoutMat(lit, "M_MeadowFlower", "Assets/Textures/Tex_Meadow_Wildflower.png");

            // HeroKit maps
            mats["KitDoor"] = MakeTexMat(lit, "M_KitDoor", "Assets/Models/HeroKits/Bunker_Doors/Bunker_DoorPanel_BaseColor.png", 0.55f, 0.35f);
            mats["KitFrame"] = MakeTexMat(lit, "M_KitFrame", "Assets/Models/HeroKits/Bunker_Doors/Bunker_Frame_BaseColor.png", 0.55f, 0.35f);
            mats["KitWheel"] = MakeTexMat(lit, "M_KitWheel", "Assets/Models/HeroKits/Bunker_Doors/Bunker_Wheel_BaseColor.png", 0.65f, 0.40f);
            mats["KitLadder"] = MakeTexMat(lit, "M_KitLadder", "Assets/Models/HeroKits/Ladder/Ladder_BaseColor.png", 0.72f, 0.45f);
            mats["KitLightBase"] = MakeTexMat(lit, "M_KitLightBase", "Assets/Models/HeroKits/Industrial_Light/Bulkhead_Base_BaseColor.png", 0.60f, 0.35f);
            mats["KitLightGlass"] = MakeEmissiveMat(lit, "M_KitLightGlass", new Color(0.84f, 0.90f, 0.72f, 1f), new Color(0.84f, 0.90f, 0.72f, 1f) * 2.2f);
            mats["RedLED"] = MakeEmissiveMat(lit, "M_RedLED", RetroPalette.AccentAlert, RetroPalette.AccentAlert * 3.0f);
            mats["WarmGlow"] = MakeEmissiveMat(lit, "M_WarmGlow", RetroPalette.AccentOchre, RetroPalette.AccentOchre * 1.4f);
            mats["MeterBarWhite"] = MakeEmissiveMat(lit, "M_MeterBarWhite", new Color(0.92f, 0.94f, 0.96f, 1f), new Color(0.90f, 0.92f, 0.95f, 1f) * 1.4f);
            mats["MeterBarYellow"] = MakeEmissiveMat(lit, "M_MeterBarYellow", new Color(0.96f, 0.78f, 0.14f, 1f), new Color(0.96f, 0.76f, 0.12f, 1f) * 1.6f);
            mats["MeterBarGreen"] = MakeEmissiveMat(lit, "M_MeterBarGreen", new Color(0.22f, 0.88f, 0.43f, 1f), new Color(0.22f, 0.88f, 0.43f, 1f) * 1.7f);
            mats["MeterBarDim"] = MakeEmissiveMat(lit, "M_MeterBarDim", new Color(0.14f, 0.14f, 0.14f, 1f), Color.black);

            var stainMat = MakeCutoutMat(lit, "M_Z2FloorStain", "Assets/Textures/Tex_Z2_FloorStainClue.png");
            stainMat.SetFloat("_Cutoff", 0.28f);
            stainMat.SetFloat("_Metallic", 0f);
            stainMat.SetFloat("_Smoothness", 0.15f);
            EditorUtility.SetDirty(stainMat);
            mats["Z2FloorStain"] = stainMat;

            var waterMat = new Material(lit);
            waterMat.SetFloat("_Surface", 1f);
            waterMat.SetFloat("_Blend", 0f);
            waterMat.SetColor("_BaseColor", new Color(0.05f, 0.10f, 0.11f, 0.80f));
            waterMat.SetFloat("_Smoothness", 0.85f);
            waterMat.renderQueue = 3000;
            AssetDatabase.CreateAsset(waterMat, "Assets/Materials/M_WaterFlood.mat");
            mats["WaterFlood"] = waterMat;

            var steamMat = new Material(Shader.Find("Bunker Escape/Steam Jet"));
            steamMat.SetColor("_BaseColor", new Color(0.84f, 0.88f, 0.90f, 0.45f));
            steamMat.renderQueue = 3000;
            AssetDatabase.CreateAsset(steamMat, "Assets/Materials/M_SteamJet.mat");
            mats["SteamJet"] = steamMat;

            var silMat = new Material(lit);
            silMat.SetColor("_BaseColor", new Color(0.02f, 0.02f, 0.03f, 1f));
            silMat.SetFloat("_Smoothness", 0f);
            AssetDatabase.CreateAsset(silMat, "Assets/Materials/M_Silhouette.mat");
            mats["Silhouette"] = silMat;

            var skinMat = new Material(lit);
            skinMat.SetColor("_BaseColor", new Color(0.76f, 0.59f, 0.47f, 1f));
            skinMat.SetFloat("_Metallic", 0f);
            skinMat.SetFloat("_Smoothness", 0.15f);
            AssetDatabase.CreateAsset(skinMat, "Assets/Materials/M_MotherSkin.mat");
            mats["MotherSkin"] = skinMat;

            var sleeveMat = new Material(lit);
            sleeveMat.SetColor("_BaseColor", new Color(0.24f, 0.30f, 0.33f, 1f));
            sleeveMat.SetFloat("_Metallic", 0f);
            sleeveMat.SetFloat("_Smoothness", 0.15f);
            AssetDatabase.CreateAsset(sleeveMat, "Assets/Materials/M_MotherSleeve.mat");
            mats["MotherSleeve"] = sleeveMat;

            AssetDatabase.SaveAssets();
            return mats;
        }

        private static Material MakeTexMat(Shader shader, string matName, string texPath, float metallic, float smoothness)
        {
            var mat = new Material(shader);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null) mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            string assetPath = $"Assets/Materials/{matName}.mat";
            AssetDatabase.CreateAsset(mat, assetPath);
            return mat;
        }

        private static Material MakeCutoutMat(Shader shader, string matName, string texPath)
        {
            var mat = MakeTexMat(shader, matName, texPath, 0.4f, 0.25f);
            mat.SetFloat("_AlphaClip", 1f);
            mat.SetFloat("_Cutoff", 0.45f);
            mat.EnableKeyword("_ALPHATEST_ON");
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material MakeUvInkMat(Shader shader, string matName, string texPath)
        {
            var mat = MakeTexMat(shader, matName, texPath, 0f, 0f);
            mat.SetFloat("_Surface", 1f);
            mat.SetFloat("_Blend", 0f);
            mat.SetFloat("_SrcBlend", 5f);
            mat.SetFloat("_DstBlend", 10f);
            mat.SetFloat("_ZWrite", 0f);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.renderQueue = 3000;
            mat.SetColor("_BaseColor", new Color(0.72f, 0.48f, 1.0f, 0f));
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null) mat.SetTexture("_EmissionMap", tex);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", Color.black);
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material MakeEmissiveMat(Shader shader, string matName, Color baseCol, Color emissionCol)
        {
            var mat = new Material(shader);
            mat.SetColor("_BaseColor", baseCol);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emissionCol);
            AssetDatabase.CreateAsset(mat, $"Assets/Materials/{matName}.mat");
            return mat;
        }

        public static VolumeProfile CreateVolumeProfile(string fileName, bool sunnyEnding)
        {
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);

            var bloom = profile.Add<Bloom>(true);
            bloom.threshold.Override(sunnyEnding ? 0.72f : 0.88f);
            bloom.intensity.Override(sunnyEnding ? 0.95f : 0.45f);

            var vig = profile.Add<Vignette>(true);
            vig.intensity.Override(sunnyEnding ? 0.08f : 0.22f);
            vig.smoothness.Override(0.42f);

            var chrom = profile.Add<ChromaticAberration>(true);
            chrom.intensity.Override(sunnyEnding ? 0f : 0.02f);

            var colorAdj = profile.Add<ColorAdjustments>(true);
            colorAdj.saturation.Override(sunnyEnding ? 12f : -14f);
            colorAdj.contrast.Override(sunnyEnding ? 8f : 14f);

            string path = $"Assets/Settings/{fileName}.asset";
            AssetDatabase.CreateAsset(profile, path);
            return profile;
        }

        public static GameObject SpawnSubMesh(
            string fbxPath,
            string subName,
            Transform parent,
            Vector3 pos,
            Vector3 euler,
            Material mat = null,
            bool addBoxCollider = false,
            string rename = null)
        {
            GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (fbx == null)
            {
                Debug.LogWarning($"Missing FBX: {fbxPath}");
                return new GameObject(rename ?? subName);
            }

            Transform found = null;
            foreach (var t in fbx.GetComponentsInChildren<Transform>(true))
            {
                if (string.Equals(t.name, subName, StringComparison.OrdinalIgnoreCase))
                {
                    found = t;
                    break;
                }
            }

            GameObject inst = found != null
                ? UnityEngine.Object.Instantiate(found.gameObject)
                : UnityEngine.Object.Instantiate(fbx);

            inst.name = rename ?? subName;
            inst.transform.SetParent(parent, false);
            inst.transform.localPosition = pos;
            inst.transform.localRotation = Quaternion.Euler(euler);
            inst.transform.localScale = Vector3.one;

            if (mat != null)
            {
                foreach (var r in inst.GetComponentsInChildren<Renderer>(true))
                {
                    var arr = new Material[r.sharedMaterials.Length];
                    for (int i = 0; i < arr.Length; i++) arr[i] = mat;
                    r.sharedMaterials = arr;
                }
            }

            if (addBoxCollider)
            {
                foreach (var mf in inst.GetComponentsInChildren<MeshFilter>(true))
                {
                    if (mf.gameObject.GetComponent<Collider>() == null)
                    {
                        mf.gameObject.AddComponent<BoxCollider>();
                    }
                }
            }

            return inst;
        }

        public static GameObject SpawnWholeFbx(
            string fbxPath,
            Transform parent,
            Vector3 pos,
            Vector3 euler,
            Material defaultMat,
            string rename)
        {
            GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (fbx == null) return new GameObject(rename);
            GameObject inst = UnityEngine.Object.Instantiate(fbx);
            inst.name = rename;
            inst.transform.SetParent(parent, false);
            inst.transform.localPosition = pos;
            inst.transform.localRotation = Quaternion.Euler(euler);
            if (defaultMat != null)
            {
                foreach (var r in inst.GetComponentsInChildren<Renderer>(true))
                {
                    var arr = new Material[r.sharedMaterials.Length];
                    for (int i = 0; i < arr.Length; i++) arr[i] = defaultMat;
                    r.sharedMaterials = arr;
                }
            }
            return inst;
        }

        public static void PlaceBottomAt(GameObject go, float worldY)
        {
            if (go == null) return;
            var renderers = go.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0) return;
            Bounds b = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
            float dy = worldY - b.min.y;
            go.transform.position += new Vector3(0f, dy, 0f);
        }

        public static void AlignCenterXYTo(GameObject obj, GameObject target, float offsetX = 0f, float offsetY = 0f)
        {
            if (obj == null || target == null) return;
            var ro = obj.GetComponentInChildren<Renderer>(true);
            var rt = target.GetComponentInChildren<Renderer>(true);
            if (ro == null || rt == null) return;
            Bounds bo = ro.bounds;
            Bounds bt = rt.bounds;
            obj.transform.position += new Vector3((bt.center.x + offsetX) - bo.center.x, (bt.center.y + offsetY) - bo.center.y, 0f);
        }

        public static void PointBoneDir(Transform root, string boneName, string childBoneName, Vector3 desiredWorldDir)
        {
            Transform bone = FindDeepChild(root, boneName);
            Transform child = FindDeepChild(root, childBoneName);
            if (bone == null || child == null || desiredWorldDir.sqrMagnitude < 0.0001f) return;
            Vector3 cur = child.position - bone.position;
            if (cur.sqrMagnitude < 0.0001f) return;
            bone.rotation = Quaternion.FromToRotation(cur.normalized, desiredWorldDir.normalized) * bone.rotation;
        }

        public static Transform FindDeepChild(Transform root, string childName)
        {
            if (root == null) return null;
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == childName) return t;
            }
            return null;
        }

        public static void PoseCharacterArmsDown(Transform root)
        {
            Vector3 f = root.forward;
            Vector3 r = root.right;
            Vector3 d = Vector3.down;
            PointBoneDir(root, "UpperArm.L", "LowerArm.L", d * 0.90f - r * 0.28f + f * 0.12f);
            PointBoneDir(root, "LowerArm.L", "Hand.L", d * 0.85f + f * 0.35f - r * 0.10f);
            PointBoneDir(root, "UpperArm.R", "LowerArm.R", d * 0.90f + r * 0.28f + f * 0.12f);
            PointBoneDir(root, "LowerArm.R", "Hand.R", d * 0.85f + f * 0.35f + r * 0.10f);
        }

        public static void PoseCharacterWaving(Transform root)
        {
            Vector3 f = root.forward;
            Vector3 r = root.right;
            Vector3 u = Vector3.up;
            Vector3 d = Vector3.down;
            PointBoneDir(root, "UpperArm.L", "LowerArm.L", d * 0.90f - r * 0.28f + f * 0.10f);
            PointBoneDir(root, "LowerArm.L", "Hand.L", d * 0.88f + f * 0.30f);
            PointBoneDir(root, "UpperArm.R", "LowerArm.R", u * 0.65f + r * 0.72f + f * 0.20f);
            PointBoneDir(root, "LowerArm.R", "Hand.R", u * 0.92f + r * 0.25f + f * 0.15f);
        }

        public static Canvas CreateOverlayCanvas(string name, int sortOrder = 10)
        {
            var go = new GameObject(name);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;

            var scaler = go.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            go.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            return canvas;
        }

        public static void EnsureEventSystem()
        {
            var existing = UnityEngine.Object.FindAnyObjectByType<EventSystem>();
            if (existing != null)
            {
                if (existing.GetComponent<InputSystemUIInputModule>() == null)
                {
                    existing.gameObject.AddComponent<InputSystemUIInputModule>();
                }
                return;
            }
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
        }

        public static RectTransform CreatePanel(
            Transform parent,
            string name,
            Color bg,
            Sprite sprite,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 anchoredPos,
            Vector2 sizeDelta)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            var img = go.AddComponent<UnityEngine.UI.Image>();
            img.color = bg;
            if (sprite != null)
            {
                img.sprite = sprite;
                if (sprite.name == "UI_Panel" || sprite.name == "UI_YellowBorder") img.type = UnityEngine.UI.Image.Type.Sliced;
            }
            img.raycastTarget = false;
            return rt;
        }

        public static TMPro.TextMeshProUGUI CreateTmp(
            Transform parent,
            string name,
            string text,
            float fontSize,
            Color color,
            TMPro.TextAlignmentOptions align,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 anchoredPos,
            Vector2 sizeDelta,
            TMPro.FontStyles style = TMPro.FontStyles.Normal)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            var tmp = go.AddComponent<TMPro.TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = align;
            tmp.fontStyle = style;
            tmp.raycastTarget = false;
            return tmp;
        }

        public static UnityEngine.UI.Button CreateRetroButton(
            Transform parent,
            string name,
            string label,
            Sprite bgSprite,
            Vector2 anchoredPos,
            Vector2 sizeDelta,
            float fontSize = 24f,
            Color? fillOverride = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rt = go.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            var img = go.AddComponent<UnityEngine.UI.Image>();
            img.sprite = bgSprite;
            if (bgSprite != null && bgSprite.name == "UI_Panel") img.type = UnityEngine.UI.Image.Type.Sliced;
            img.color = fillOverride ?? RetroPalette.PanelMid;

            var btn = go.AddComponent<UnityEngine.UI.Button>();
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.22f, 1.18f, 1.05f, 1f);
            colors.pressedColor = new Color(0.75f, 0.75f, 0.72f, 1f);
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.45f);
            btn.colors = colors;

            CreateTmp(
                go.transform,
                "Label",
                label,
                fontSize,
                RetroPalette.TextPrimary,
                TMPro.TextAlignmentOptions.Center,
                Vector2.zero,
                Vector2.one,
                Vector2.zero,
                Vector2.zero,
                TMPro.FontStyles.Bold);
            return btn;
        }

        public static SettingsOverlayController BuildSettingsOverlay(Transform canvasRoot, Dictionary<string, Sprite> sprites)
        {
            var rootRt = CreatePanel(canvasRoot, "SettingsOverlay", RetroPalette.ScrimDark, sprites["UI_Flat"], Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            rootRt.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;

            var box = CreatePanel(rootRt, "SettingsBox", RetroPalette.PanelDark, sprites["UI_Panel"],
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(960f, 760f));
            CreateTmp(box, "Header", "SETTINGS", 36f, RetroPalette.AccentOchre, TMPro.TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -44f), new Vector2(-80f, 52f), TMPro.FontStyles.Bold);

            (UnityEngine.UI.Slider sl, TMPro.TextMeshProUGUI valTmp) MakeSliderRow(string label, float y, float min, float max)
            {
                CreateTmp(box, label + "_Lbl", label, 22f, RetroPalette.TextPrimary, TMPro.TextAlignmentOptions.Left,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-230f, y), new Vector2(360f, 36f));

                var sGo = new GameObject(label + "_Slider");
                sGo.transform.SetParent(box, false);
                var sRt = sGo.AddComponent<RectTransform>();
                sRt.anchoredPosition = new Vector2(95f, y);
                sRt.sizeDelta = new Vector2(280f, 26f);
                var bg = CreatePanel(sRt, "Background", RetroPalette.PanelMid, sprites["UI_Panel"], Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                var fillArea = CreatePanel(sRt, "FillArea", Color.clear, null, new Vector2(0f, 0.15f), new Vector2(1f, 0.85f), Vector2.zero, new Vector2(-12f, 0f));
                var fill = CreatePanel(fillArea, "Fill", RetroPalette.AccentOchre, sprites["UI_Flat"], Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                var handleArea = CreatePanel(sRt, "HandleSlideArea", Color.clear, null, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-16f, 0f));
                var handle = CreatePanel(handleArea, "Handle", RetroPalette.TextPrimary, sprites["UI_Flat"], Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(18f, 30f));

                var slider = sGo.AddComponent<UnityEngine.UI.Slider>();
                slider.minValue = min;
                slider.maxValue = max;
                slider.fillRect = fill;
                slider.handleRect = handle;
                slider.targetGraphic = handle.GetComponent<UnityEngine.UI.Image>();
                bg.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;

                var vTmp = CreateTmp(box, label + "_Val", "100%", 20f, RetroPalette.TextSecondary, TMPro.TextAlignmentOptions.Right,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(350f, y), new Vector2(110f, 36f));
                return (slider, vTmp);
            }

            UnityEngine.UI.Toggle MakeToggleRow(string label, float y)
            {
                CreateTmp(box, label + "_Lbl", label, 22f, RetroPalette.TextPrimary, TMPro.TextAlignmentOptions.Left,
                    new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-230f, y), new Vector2(360f, 36f));

                var tGo = new GameObject(label + "_Toggle");
                tGo.transform.SetParent(box, false);
                var tRt = tGo.AddComponent<RectTransform>();
                tRt.anchoredPosition = new Vector2(-20f, y);
                tRt.sizeDelta = new Vector2(36f, 36f);
                var boxImg = tGo.AddComponent<UnityEngine.UI.Image>();
                boxImg.sprite = sprites["UI_Panel"];
                boxImg.color = RetroPalette.PanelMid;
                var check = CreatePanel(tRt, "Checkmark", RetroPalette.AccentGreen, sprites["UI_Flat"],
                    new Vector2(0.2f, 0.2f), new Vector2(0.8f, 0.8f), Vector2.zero, Vector2.zero);
                var toggle = tGo.AddComponent<UnityEngine.UI.Toggle>();
                toggle.targetGraphic = boxImg;
                toggle.graphic = check.GetComponent<UnityEngine.UI.Image>();
                return toggle;
            }

            var (mS, mT) = MakeSliderRow("Master Volume", 225f, 0f, 1f);
            var (muS, muT) = MakeSliderRow("Music / Ambience", 170f, 0f, 1f);
            var (fxS, fxT) = MakeSliderRow("Sound Effects", 115f, 0f, 1f);
            var (voS, voT) = MakeSliderRow("Voice / Dialogue", 60f, 0f, 1f);
            var (seS, seT) = MakeSliderRow("Mouse Sensitivity", 5f, 0.2f, 3.0f);
            var invT = MakeToggleRow("Invert Y-Axis", -55f);
            var subT = MakeToggleRow("Subtitles", -110f);
            var fsT = MakeToggleRow("Fullscreen", -165f);
            var vsT = MakeToggleRow("V-Sync", -220f);

            var resetBtn = CreateRetroButton(box, "ResetButton", "RESET DEFAULTS", sprites["UI_Panel"], new Vector2(-175f, -310f), new Vector2(260f, 54f), 20f);
            var backBtn = CreateRetroButton(box, "BackButton", "BACK", sprites["UI_Panel"], new Vector2(175f, -310f), new Vector2(240f, 54f), 22f, new Color(0.25f, 0.28f, 0.22f, 1f));

            var ctrl = rootRt.gameObject.AddComponent<SettingsOverlayController>();
            ctrl.Configure(mS, muS, fxS, voS, seS, invT, subT, fsT, vsT, mT, muT, fxT, voT, seT, resetBtn, backBtn);
            rootRt.gameObject.SetActive(false);
            return ctrl;
        }

        public static ControlsOverlayController BuildControlsOverlay(Transform canvasRoot, Dictionary<string, Sprite> sprites)
        {
            var rootRt = CreatePanel(canvasRoot, "ControlsOverlay", RetroPalette.ScrimDark, sprites["UI_Flat"], Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            rootRt.GetComponent<UnityEngine.UI.Image>().raycastTarget = true;

            var box = CreatePanel(rootRt, "ControlsBox", RetroPalette.PanelDark, sprites["UI_Panel"],
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(820f, 560f));
            CreateTmp(box, "Header", "CONTROLS", 36f, RetroPalette.AccentOchre, TMPro.TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -44f), new Vector2(-80f, 52f), TMPro.FontStyles.Bold);

            string body =
                "W / A / S / D          Move\n" +
                "MOUSE                  Look / Aim Reticle\n" +
                "E                      Interact / Pick Up / Climb Ladder\n" +
                "1 - 6 / SCROLL         Switch Held Item\n" +
                "TAB  or  I             Open Inventory (Select / Combine)\n" +
                "ESC                    Pause / Close Active Screen\n" +
                "HOLD SPACE / ESC       Skip Opening Cutscene (1.0 s)";
            CreateTmp(box, "Body", body, 24f, RetroPalette.TextPrimary, TMPro.TextAlignmentOptions.Left,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(720f, 300f));

            var backBtn = CreateRetroButton(box, "BackButton", "BACK", sprites["UI_Panel"], new Vector2(0f, -205f), new Vector2(240f, 56f), 22f);
            var ctrl = rootRt.gameObject.AddComponent<ControlsOverlayController>();
            ctrl.Configure(backBtn);
            rootRt.gameObject.SetActive(false);
            return ctrl;
        }
    }
}

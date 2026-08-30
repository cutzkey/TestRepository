using UnityEngine;

namespace JumpItemGame
{
    /// <summary>OnGUI 用のテラリア風ドット絵パネル / アイコン描画。</summary>
    public static class PixelUI
    {
        public static readonly Color Outline = new Color(0.05f, 0.04f, 0.08f, 1f);
        public static readonly Color Border  = new Color(0.86f, 0.78f, 0.55f, 1f);
        public static readonly Color BorderHi = new Color(0.98f, 0.93f, 0.74f, 1f);
        public static readonly Color Face    = new Color(0.13f, 0.14f, 0.30f, 0.92f);
        public static readonly Color Ink     = new Color(0.94f, 0.92f, 0.80f, 1f);
        public static readonly Color Gold    = new Color(1f, 0.83f, 0.28f, 1f);
        public static readonly Color GoldDim = new Color(0.40f, 0.34f, 0.16f, 1f);

        static Texture2D _white;
        static Texture2D _diamond;
        static Texture2D _skull;

        static Texture2D White
        {
            get
            {
                if (_white == null)
                {
                    _white = new Texture2D(1, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                    _white.SetPixel(0, 0, Color.white);
                    _white.Apply();
                }
                return _white;
            }
        }

        static Texture2D Bake(string[] rows)
        {
            int h = rows.Length, w = rows[0].Length;
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                px[y * w + x] = rows[h - 1 - y][x] == '#' ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 0);
            t.SetPixels32(px);
            t.Apply();
            return t;
        }

        static Texture2D Diamond => _diamond ??= Bake(new[]
        {
            "...#...",
            "..###..",
            ".#####.",
            "#######",
            ".#####.",
            "..###..",
            "...#...",
        });

        static Texture2D Skull => _skull ??= Bake(new[]
        {
            ".#####.",
            "#######",
            "#.#.#.#",
            "#######",
            ".#####.",
            "..#.#..",
            ".#.#.#.",
        });

        public static void Warm() { _ = White; _ = Diamond; _ = Skull; }

        public static void Fill(Rect r, Color c)
        {
            var p = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, White);
            GUI.color = p;
        }

        static Rect Inset(Rect r, float d) => new Rect(r.x + d, r.y + d, r.width - 2 * d, r.height - 2 * d);

        /// <summary>テラリア風のベベル付きパネル。</summary>
        public static void Panel(Rect r, int s)
        {
            Fill(r, Outline);
            Fill(Inset(r, s), Border);
            // 上・左の明るいハイライト
            Fill(new Rect(r.x + s, r.y + s, r.width - 2 * s, s), BorderHi);
            Fill(new Rect(r.x + s, r.y + s, s, r.height - 2 * s), BorderHi);
            Fill(Inset(r, 3 * s), Face);
        }

        public static void Icon(Texture2D tex, Rect r, Color c)
        {
            var p = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, tex);
            GUI.color = p;
        }

        public static void ChargePip(Rect r, bool filled)
        {
            Icon(Diamond, Inset(r, r.width * 0.06f), Outline);          // 縁取り
            Icon(Diamond, Inset(r, r.width * 0.18f), filled ? Gold : GoldDim);
            if (filled)
                Icon(Diamond, new Rect(r.x + r.width * 0.30f, r.y + r.height * 0.24f, r.width * 0.24f, r.height * 0.24f), BorderHi);
        }

        public static void SkullIcon(Rect r, Color c) => Icon(Skull, r, c);
    }
}

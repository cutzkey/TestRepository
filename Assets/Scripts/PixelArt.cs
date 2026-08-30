using System.Collections.Generic;
using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// 実行時にドット絵スプライトを焼くヘルパー。すべて Point フィルタでカリッと。
    /// </summary>
    public static class PixelArt
    {
        static Material _mat;

        public static Material Mat
        {
            get
            {
                if (_mat == null)
                {
                    var sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default")
                             ?? Shader.Find("Sprites/Default");
                    _mat = new Material(sh);
                }
                return _mat;
            }
        }

        /// <summary>行文字列（先頭行 = 上）とパレットからスプライトを焼く。空白/'.'/'　' は透明。</summary>
        public static Sprite Bake(string[] rows, Dictionary<char, Color32> palette, int ppu = 16, Vector2? pivot = null)
        {
            int h = rows.Length;
            int w = 0;
            foreach (var r in rows) w = Mathf.Max(w, r.Length);

            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                string row = rows[h - 1 - y]; // 下から詰める
                for (int x = 0; x < w; x++)
                {
                    char c = x < row.Length ? row[x] : '.';
                    px[y * w + x] = (c == '.' || c == ' ') ? new Color32(0, 0, 0, 0)
                        : (palette != null && palette.TryGetValue(c, out var col) ? col : new Color32(255, 255, 255, 255));
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), pivot ?? new Vector2(0.5f, 0.5f), ppu);
        }

        /// <summary>角丸の四角（1色）。cat のパーツ用。</summary>
        public static Sprite RoundRect(int w, int h, int radius, Color32 color, int ppu = 32)
        {
            w = Mathf.Max(1, w);
            h = Mathf.Max(1, h);
            radius = Mathf.Clamp(radius, 0, Mathf.Min(w, h) / 2);
            var tex = NewTex(w, h);
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool inside = true;
                int rx = Mathf.Min(x, w - 1 - x);
                int ry = Mathf.Min(y, h - 1 - y);
                if (rx < radius && ry < radius)
                {
                    int dx = radius - rx, dy = radius - ry;
                    inside = dx * dx + dy * dy <= radius * radius;
                }
                px[y * w + x] = inside ? color : new Color32(0, 0, 0, 0);
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
        }

        public static Sprite Ellipse(int w, int h, Color32 color, int ppu = 32)
        {
            w = Mathf.Max(1, w);
            h = Mathf.Max(1, h);
            var tex = NewTex(w, h);
            var px = new Color32[w * h];
            float cx = (w - 1) / 2f, cy = (h - 1) / 2f;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float nx = (x - cx) / (w / 2f), ny = (y - cy) / (h / 2f);
                px[y * w + x] = nx * nx + ny * ny <= 1f ? color : new Color32(0, 0, 0, 0);
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
        }

        public static Sprite Tri(int size, Color32 color, int ppu = 32)
        {
            var tex = NewTex(size, size);
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float t = y / (float)(size - 1);
                float half = (1f - t) * (size / 2f);
                px[y * size + x] = Mathf.Abs(x - (size - 1) / 2f) <= half ? color : new Color32(0, 0, 0, 0);
            }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), ppu);
        }

        static Texture2D NewTex(int w, int h) => new Texture2D(w, h, TextureFormat.RGBA32, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

        public static SpriteRenderer AttachSprite(GameObject go, Sprite sprite, Color color, int order)
        {
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sharedMaterial = Mat;
            sr.color = color;
            sr.sortingOrder = order;
            return sr;
        }

        public static GameObject Part(Transform parent, string name, Sprite sprite, Color color, int order,
            Vector3 localPos, Vector3? localScale = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            if (localScale.HasValue) go.transform.localScale = localScale.Value;
            AttachSprite(go, sprite, color, order);
            return go;
        }
    }
}

using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// 実行時にスプライト / ブロックを生成するヘルパー。
    /// アート素材に依存しないので、プロジェクトを開いてすぐ動く。
    /// </summary>
    public static class PrimitiveFactory
    {
        public const int GroundLayer = 6; // 名前なしでもインデックスで機能する

        static Sprite _square;
        static Sprite _circle;
        static Sprite _triangle;
        static Sprite _diamond;
        static Material _mat;

        public static Material SpriteMaterial
        {
            get
            {
                if (_mat == null)
                {
                    // URP 2D の非ライティングを優先、無ければレガシー Sprites/Default
                    var sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default")
                             ?? Shader.Find("Sprites/Default");
                    _mat = new Material(sh);
                }
                return _mat;
            }
        }

        public static Sprite Square
        {
            get
            {
                if (_square == null) _square = SolidSprite(8, 8, (_, _) => true);
                return _square;
            }
        }

        public static Sprite Circle
        {
            get
            {
                if (_circle == null)
                {
                    _circle = SolidSprite(48, 48, (x, y) =>
                    {
                        float dx = x - 23.5f, dy = y - 23.5f;
                        return dx * dx + dy * dy <= 23.5f * 23.5f;
                    });
                }
                return _circle;
            }
        }

        public static Sprite Triangle
        {
            get
            {
                if (_triangle == null)
                {
                    _triangle = SolidSprite(32, 32, (x, y) =>
                    {
                        float t = y / 31f;                 // 下=0, 上=1
                        float halfWidth = (1f - t) * 16f;  // 上に行くほど細く
                        return Mathf.Abs(x - 15.5f) <= halfWidth;
                    });
                }
                return _triangle;
            }
        }

        public static Sprite Diamond
        {
            get
            {
                if (_diamond == null)
                {
                    _diamond = SolidSprite(32, 32, (x, y) =>
                        Mathf.Abs(x - 15.5f) / 15.5f + Mathf.Abs(y - 15.5f) / 15.5f <= 1f);
                }
                return _diamond;
            }
        }

        static Sprite SolidSprite(int w, int h, System.Func<int, int, bool> inside)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                px[y * w + x] = inside(x, y) ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 0);
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), w);
        }

        /// <summary>矩形の見た目 + BoxCollider2D を持つオブジェクト。</summary>
        public static GameObject CreateBlock(string name, Rect worldRect, Color color, Transform parent,
            bool solid = true, bool trigger = false, int sortingOrder = 0)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = worldRect.center;
            go.transform.localScale = new Vector3(worldRect.width, worldRect.height, 1f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Square;
            sr.sharedMaterial = SpriteMaterial;
            sr.color = color;
            sr.sortingOrder = sortingOrder;

            if (solid || trigger)
            {
                var col = go.AddComponent<BoxCollider2D>();
                col.isTrigger = trigger;
            }
            if (solid) go.layer = GroundLayer;
            return go;
        }

        static readonly Color[] TierCore = {
            new Color(0.45f, 0.95f, 0.55f), // 1: 緑（単発）
            new Color(1f, 0.82f, 0.25f),    // 2: 金（二段）
            new Color(0.55f, 0.80f, 1f),    // 3: 空色（三段）
        };

        public static JumpItem CreateJumpItem(Vector3 pos, Transform parent, int amount)
        {
            amount = Mathf.Clamp(amount, 1, 3);
            Color core = TierCore[amount - 1];

            var go = new GameObject("JumpItem");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;

            var gem = new GameObject("Gem");
            gem.transform.SetParent(go.transform, false);
            gem.transform.localScale = new Vector3(0.5f, 0.7f, 1f);
            var sr = gem.AddComponent<SpriteRenderer>();
            sr.sprite = Diamond;
            sr.sharedMaterial = SpriteMaterial;
            sr.color = core;
            sr.sortingOrder = 6;

            var shine = new GameObject("Shine");
            shine.transform.SetParent(gem.transform, false);
            shine.transform.localPosition = new Vector3(-0.12f, 0.18f, 0f);
            shine.transform.localScale = new Vector3(0.28f, 0.28f, 1f);
            var ssr = shine.AddComponent<SpriteRenderer>();
            ssr.sprite = Diamond;
            ssr.sharedMaterial = SpriteMaterial;
            ssr.color = new Color(1f, 1f, 1f, 0.9f);
            ssr.sortingOrder = 7;

            var glow = new GameObject("Glow");
            glow.transform.SetParent(go.transform, false);
            glow.transform.localScale = Vector3.one * 1.7f;
            var gsr = glow.AddComponent<SpriteRenderer>();
            gsr.sprite = Circle;
            gsr.sharedMaterial = SpriteMaterial;
            gsr.color = new Color(core.r, core.g, core.b, 0.22f);
            gsr.sortingOrder = 5;

            // 個数を示す周回ピップ
            var pivot = new GameObject("Pips");
            pivot.transform.SetParent(go.transform, false);
            for (int i = 0; i < amount; i++)
            {
                var pip = new GameObject("Pip");
                pip.transform.SetParent(pivot.transform, false);
                float a = i * Mathf.PI * 2f / amount;
                pip.transform.localPosition = new Vector3(Mathf.Cos(a) * 0.62f, Mathf.Sin(a) * 0.62f, 0f);
                pip.transform.localScale = Vector3.one * 0.16f;
                var psr = pip.AddComponent<SpriteRenderer>();
                psr.sprite = Diamond;
                psr.sharedMaterial = SpriteMaterial;
                psr.color = Color.white;
                psr.sortingOrder = 7;
            }

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.8f;

            var item = go.AddComponent<JumpItem>();
            item.grantAmount = amount;
            return item;
        }
    }
}

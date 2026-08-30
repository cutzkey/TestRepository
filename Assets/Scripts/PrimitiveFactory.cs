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

        public static JumpItem CreateJumpItem(Vector3 pos, Transform parent)
        {
            var go = new GameObject("JumpItem");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;
            go.transform.localScale = new Vector3(0.7f, 0.7f, 1f);

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Circle;
            sr.sharedMaterial = SpriteMaterial;
            sr.color = new Color(1f, 0.86f, 0.2f);
            sr.sortingOrder = 5;

            var glow = new GameObject("Glow");
            glow.transform.SetParent(go.transform, false);
            glow.transform.localScale = Vector3.one * 1.6f;
            var gsr = glow.AddComponent<SpriteRenderer>();
            gsr.sprite = Circle;
            gsr.sharedMaterial = SpriteMaterial;
            gsr.color = new Color(1f, 0.9f, 0.3f, 0.25f);
            gsr.sortingOrder = 4;

            var col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.75f;

            return go.AddComponent<JumpItem>();
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// 5x7 ビットマップフォント。OnGUI から GUI.DrawTextureWithTexCoords で描画する。
    /// 大文字・数字・記号のみ（テラリア風の英字 UI 用）。
    /// </summary>
    public static class PixelFont
    {
        public const int GW = 5;
        public const int GH = 7;
        public const int Advance = 6; // 文字送り（1px 字間）

        static Texture2D _atlas;
        static readonly Dictionary<char, int> _index = new();

        // bits = 7 個のスペース区切りトークン（各 5 文字、先頭 = 上の行、'#' = 点灯）
        static readonly (char c, string bits)[] Glyphs =
        {
            (' ', "..... ..... ..... ..... ..... ..... ....."),
            ('A', ".###. #...# #...# ##### #...# #...# #...#"),
            ('B', "####. #...# #...# ####. #...# #...# ####."),
            ('C', ".###. #...# #.... #.... #.... #...# .###."),
            ('D', "####. #...# #...# #...# #...# #...# ####."),
            ('E', "##### #.... #.... ###.. #.... #.... #####"),
            ('F', "##### #.... #.... ###.. #.... #.... #...."),
            ('G', ".###. #...# #.... #.### #...# #...# .###."),
            ('H', "#...# #...# #...# ##### #...# #...# #...#"),
            ('I', ".###. ..#.. ..#.. ..#.. ..#.. ..#.. .###."),
            ('J', "..### ...#. ...#. ...#. #..#. #..#. .##.."),
            ('K', "#...# #..#. #.#.. ##... #.#.. #..#. #...#"),
            ('L', "#.... #.... #.... #.... #.... #.... #####"),
            ('M', "#...# ##.## #.#.# #.#.# #...# #...# #...#"),
            ('N', "#...# #...# ##..# #.#.# #..## #...# #...#"),
            ('O', ".###. #...# #...# #...# #...# #...# .###."),
            ('P', "####. #...# #...# ####. #.... #.... #...."),
            ('Q', ".###. #...# #...# #...# #.#.# #..#. .##.#"),
            ('R', "####. #...# #...# ####. #.#.. #..#. #...#"),
            ('S', ".#### #.... #.... .###. ....# ....# ####."),
            ('T', "##### ..#.. ..#.. ..#.. ..#.. ..#.. ..#.."),
            ('U', "#...# #...# #...# #...# #...# #...# .###."),
            ('V', "#...# #...# #...# #...# #...# .#.#. ..#.."),
            ('W', "#...# #...# #...# #.#.# #.#.# ##.## #...#"),
            ('X', "#...# #...# .#.#. ..#.. .#.#. #...# #...#"),
            ('Y', "#...# #...# .#.#. ..#.. ..#.. ..#.. ..#.."),
            ('Z', "##### ....# ...#. ..#.. .#... #.... #####"),
            ('0', ".###. #...# #..## #.#.# ##..# #...# .###."),
            ('1', "..#.. .##.. ..#.. ..#.. ..#.. ..#.. .###."),
            ('2', ".###. #...# ....# ...#. ..#.. .#... #####"),
            ('3', "##### ...#. ..##. ....# ....# #...# .###."),
            ('4', "...#. ..##. .#.#. #..#. ##### ...#. ...#."),
            ('5', "##### #.... ####. ....# ....# #...# .###."),
            ('6', ".###. #.... #.... ####. #...# #...# .###."),
            ('7', "##### ....# ...#. ..#.. .#... .#... .#..."),
            ('8', ".###. #...# #...# .###. #...# #...# .###."),
            ('9', ".###. #...# #...# .#### ....# ....# .###."),
            ('.', "..... ..... ..... ..... ..... .##.. .##.."),
            (',', "..... ..... ..... ..... .##.. .##.. .#..."),
            ('!', "..#.. ..#.. ..#.. ..#.. ..#.. ..... ..#.."),
            ('?', ".###. #...# ....# ...#. ..#.. ..... ..#.."),
            (':', "..... .##.. .##.. ..... .##.. .##.. ....."),
            ('-', "..... ..... ..... ##### ..... ..... ....."),
            ('+', "..... ..#.. ..#.. ##### ..#.. ..#.. ....."),
            ('=', "..... ..... ##### ..... ##### ..... ....."),
            ('/', "....# ....# ...#. ..#.. .#... #.... #...."),
            ('\'', "..#.. ..#.. ..#.. ..... ..... ..... ....."),
            ('(', "...#. ..#.. .#... .#... .#... ..#.. ...#."),
            (')', ".#... ..#.. ...#. ...#. ...#. ..#.. .#..."),
            ('*', "..... #.#.# .###. ##### .###. #.#.# ....."),
            ('>', "#.... .#... ..#.. ...#. ..#.. .#... #...."),
            ('<', "....# ...#. ..#.. .#... ..#.. ...#. ....#"),
        };

        static void EnsureAtlas()
        {
            if (_atlas != null) return;
            int n = Glyphs.Length;
            _atlas = new Texture2D(GW * n, GH, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            var px = new Color32[GW * n * GH];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, 0);

            for (int i = 0; i < n; i++)
            {
                _index[Glyphs[i].c] = i;
                var rows = Glyphs[i].bits.Split(' ');
                for (int r = 0; r < GH && r < rows.Length; r++)
                {
                    string row = rows[r];
                    int texY = GH - 1 - r;
                    for (int cx = 0; cx < GW && cx < row.Length; cx++)
                        if (row[cx] == '#')
                            px[texY * (GW * n) + i * GW + cx] = new Color32(255, 255, 255, 255);
                }
            }
            _atlas.SetPixels32(px);
            _atlas.Apply();
        }

        public static void Warm() => EnsureAtlas();

        public static int Width(string s, int scale)
            => (string.IsNullOrEmpty(s) ? 0 : s.Length * Advance - 1) * scale;

        public static int Height(int scale) => GH * scale;

        public enum Align { Left, Center, Right }

        /// <summary>OnGUI 内で呼ぶ。x,y は左上基準。</summary>
        public static void Draw(float x, float y, string text, int scale, Color color, Align align = Align.Left)
        {
            if (string.IsNullOrEmpty(text)) return;
            EnsureAtlas();
            text = text.ToUpperInvariant();

            if (align == Align.Center) x -= Width(text, scale) / 2f;
            else if (align == Align.Right) x -= Width(text, scale);

            int n = Glyphs.Length;
            var prev = GUI.color;
            GUI.color = color;
            float penX = x;
            foreach (char ch in text)
            {
                if (_index.TryGetValue(ch, out int gi) || _index.TryGetValue('?', out gi))
                {
                    var screen = new Rect(penX, y, GW * scale, GH * scale);
                    var tc = new Rect(gi / (float)n, 0f, 1f / n, 1f);
                    GUI.DrawTextureWithTexCoords(screen, _atlas, tc);
                }
                penX += Advance * scale;
            }
            GUI.color = prev;
        }
    }
}

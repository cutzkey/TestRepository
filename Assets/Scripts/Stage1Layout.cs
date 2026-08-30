using System.Collections.Generic;
using UnityEngine;

namespace JumpItemGame
{
    public struct LevelData
    {
        public Vector2 playerStart;
        public float killY;
        public List<Rect> ground;
        public List<Rect> hazards;
        public List<Vector2> itemSpawners;
        public List<Vector2> checkpoints;
        public Vector2 goal;
    }

    /// <summary>
    /// ステージ1のレイアウト定義（数値だけ触ればステージ調整できる）。
    /// 左から右へ、6 セクション構成：
    ///   A 導入(平地で仕組みを覚える) / B 最初のギャップ /
    ///   C 上り階段(段ごとにアイテム) / D 棘越え /
    ///   E 浮き足場+奈落 / F 最後の上りとゴール
    /// 目安：横 3〜3.5 のギャップ、段差 1〜1.5 は 1 ジャンプで届く。
    /// </summary>
    public static class Stage1Layout
    {
        // top = 上面の Y、thick = 厚み
        static Rect Slab(float xMin, float xMax, float top, float thick = 2f)
            => new Rect(xMin, top - thick, xMax - xMin, thick);

        public static LevelData Build()
        {
            var g = new List<Rect>();
            var h = new List<Rect>();
            var s = new List<Vector2>();
            var c = new List<Vector2>();

            // ---- A: 導入（平地） ----
            g.Add(Slab(-9f, 9f, 0f, 2.5f));
            s.Add(new Vector2(-1.5f, 0.8f));   // S1: 最初の1個。取ってその場ジャンプ→次のギャップへ

            // ---- B: 最初のギャップ ----
            // gap 9 .. 12.5 (3.5) は奈落
            g.Add(Slab(12.5f, 24f, 0f, 2.5f));
            c.Add(new Vector2(13.5f, 0.2f));   // CP1
            s.Add(new Vector2(18f, 0.8f));     // S2

            // ---- C: 上り階段 ----
            g.Add(Slab(27.5f, 31f, 1.2f, 3.2f));   // gap 24..27.5 = 3.5
            s.Add(new Vector2(29f, 2.0f));         // S3
            g.Add(Slab(34f, 37.5f, 2.6f, 4.6f));   // gap 31..34 = 3, 段差 1.4
            s.Add(new Vector2(35.7f, 3.4f));       // S4
            g.Add(Slab(40.5f, 45f, 3.6f, 5.6f));   // gap 37.5..40.5 = 3, 段差 1.0（広め休憩）
            s.Add(new Vector2(42.5f, 4.4f));       // S5
            c.Add(new Vector2(41.5f, 3.8f));       // CP2

            // ---- D: 棘越え ----
            // 45 .. 49 は棘の奈落（横 4.0 の思い切ったジャンプ）。S5 を取って一気に飛び越える
            h.Add(new Rect(45f, -1.6f, 4f, 1.4f));           // 棘（見た目＋落下時の保険。基本は落下死）
            g.Add(Slab(49f, 56f, 3.6f, 5.6f));               // 着地場
            s.Add(new Vector2(51f, 4.4f));                   // S6
            c.Add(new Vector2(50f, 3.8f));                   // CP3

            // ---- E: 浮き足場 + 奈落 ----
            h.Add(new Rect(56f, -1.8f, 20f, 1.2f));          // 下の棘（見た目＋保険。基本は落下死）
            g.Add(Slab(58.5f, 61.4f, 4.0f, 0.7f));           // E1  gap 56..58.5 = 2.5
            s.Add(new Vector2(59.9f, 4.7f));                 // S7
            g.Add(Slab(64f, 66.9f, 3.4f, 0.7f));             // E2  gap 61.4..64 = 2.6
            s.Add(new Vector2(65.4f, 4.1f));                 // S8
            g.Add(Slab(69.5f, 72.4f, 4.2f, 0.7f));           // E3  gap 66.9..69.5 = 2.6, 段差 0.8
            s.Add(new Vector2(70.9f, 4.9f));                 // S9
            g.Add(Slab(75f, 85f, 1.5f, 3.5f));               // 安全地帯  gap 72.4..75 = 2.6（下り）
            s.Add(new Vector2(79f, 2.3f));                   // S10
            c.Add(new Vector2(76f, 1.7f));                   // CP4

            // ---- F: 最後の上りとゴール ----
            g.Add(Slab(88f, 91f, 2.6f, 3.6f));               // gap 85..88 = 3
            s.Add(new Vector2(89.5f, 3.4f));                 // S11
            g.Add(Slab(94f, 97.5f, 3.8f, 4.8f));             // gap 91..94 = 3
            s.Add(new Vector2(95.7f, 4.6f));                 // S12
            g.Add(Slab(100.5f, 111f, 4.8f, 6f));             // ゴール台  gap 97.5..100.5 = 3

            return new LevelData
            {
                playerStart = new Vector2(-6f, 1.5f),
                killY = -3f,
                ground = g,
                hazards = h,
                itemSpawners = s,
                checkpoints = c,
                goal = new Vector2(106f, 5.6f),
            };
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// ステージ2（高難易度）。ほぼ足場がなく、**空中に浮くアイテムを取って
    /// その場で二段ジャンプ**を繰り返して渡っていく空中チェイン。
    /// アイテムを1つでも取り逃すと落下＝ミス。
    ///
    /// 目安：地上/空中ジャンプ1回で 横 ~6 / 上 ~3.4。
    /// 空中アイテムはおおむね「ジャンプの頂点あたり」に置いてある。
    /// </summary>
    public static class Stage2Layout
    {
        static Rect Slab(float xMin, float xMax, float top, float thick)
            => new Rect(xMin, top - thick, xMax - xMin, thick);

        public static LevelData Build()
        {
            var g = new List<Rect>();
            var h = new List<Rect>();
            var s = new List<SpawnDef>();
            var c = new List<Vector2>();

            // 足場（少ない）
            g.Add(Slab(-5f, 2f, 0f, 2.5f));      // スタート
            g.Add(Slab(10f, 14f, 0.5f, 2.5f));
            g.Add(Slab(23f, 27f, 1.0f, 2.5f));
            g.Add(Slab(42f, 47f, 1.5f, 3f));
            g.Add(Slab(66f, 71f, 10.5f, 3f));
            g.Add(Slab(90f, 95f, 12.0f, 3f));
            g.Add(Slab(110f, 121f, 5.0f, 4f));   // ゴール台

            // 足場の上のアイテム（次の発射用）
            s.Add(new SpawnDef(-1.5f, 0.9f, 1));
            s.Add(new SpawnDef(12f, 1.5f, 1));
            s.Add(new SpawnDef(25f, 2.0f, 1));
            s.Add(new SpawnDef(44.5f, 2.6f, 1));
            s.Add(new SpawnDef(68.5f, 11.6f, 1));
            s.Add(new SpawnDef(92.5f, 13.1f, 1));

            // ==== 空中アイテム（頂点付近に配置。取り逃すと落下）====
            // 区間1: スタート → P1（1個）
            s.Add(new SpawnDef(5.5f, 3.6f, 1));
            // 区間2: P1 → P2（2個）
            s.Add(new SpawnDef(17f, 4.2f, 1));
            s.Add(new SpawnDef(21f, 4.0f, 1));
            // 区間3: P2 → P3（3個・長い）
            s.Add(new SpawnDef(31f, 4.4f, 1));
            s.Add(new SpawnDef(36f, 4.8f, 1));
            s.Add(new SpawnDef(40f, 3.6f, 1));
            // 区間4: P3 → P4（上りチェイン）
            s.Add(new SpawnDef(51f, 4.6f, 1));
            s.Add(new SpawnDef(56f, 6.8f, 1));
            s.Add(new SpawnDef(61f, 9.0f, 1));
            // 区間5: P4 → P5（高所を横に。リズム難）
            s.Add(new SpawnDef(76f, 12.6f, 1));
            s.Add(new SpawnDef(81f, 12.2f, 1));
            s.Add(new SpawnDef(86f, 13.0f, 1));
            // 区間6: P5 → ゴール（下り）
            s.Add(new SpawnDef(100f, 10.0f, 1));
            s.Add(new SpawnDef(105f, 7.4f, 1));

            // チェックポイント（足場上）
            c.Add(new Vector2(43.5f, 1.7f));
            c.Add(new Vector2(67f, 10.7f));
            c.Add(new Vector2(91f, 12.2f));

            // 奈落の棘（見た目＋保険。基本は落下死）
            h.Add(new Rect(2f, -1.8f, 108f, 1.2f));

            return new LevelData
            {
                playerStart = new Vector2(-2f, 1.4f),
                killY = -4f,
                ground = g,
                hazards = h,
                itemSpawners = s,
                checkpoints = c,
                goal = new Vector2(115f, 5.9f),
            };
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace JumpItemGame
{
    public struct SpawnDef
    {
        public Vector2 pos;
        public int amount; // 付与ストック数（1=単発, 2=二段, 3=三段）
        public SpawnDef(float x, float y, int a) { pos = new Vector2(x, y); amount = a; }
    }

    public struct LevelData
    {
        public Vector2 playerStart;
        public float killY;
        public List<Rect> ground;
        public List<Rect> hazards;
        public List<SpawnDef> itemSpawners;
        public List<Vector2> checkpoints;
        public Vector2 goal;
    }

    /// <summary>
    /// ステージ1のレイアウト。左→右に 7 セクション：
    ///   A 導入 / B ギャップ / C 上り階段(単発を連続) /
    ///   D 二段ジャンプ登場(横に広いギャップ) / E 二段で高く登る /
    ///   F 棘の谷を空中ジャンプで渡る / G 降りてゴール
    /// 単発ジャンプの到達：横 ~6 / 上 ~3.4。二段だとおよそ倍。
    /// 数値をいじればステージ調整可能。
    /// </summary>
    public static class Stage1Layout
    {
        static Rect Slab(float xMin, float xMax, float top, float thick)
            => new Rect(xMin, top - thick, xMax - xMin, thick);

        public static LevelData Build()
        {
            var g = new List<Rect>();
            var h = new List<Rect>();
            var s = new List<SpawnDef>();
            var c = new List<Vector2>();

            // ---- A: 導入 ----
            g.Add(Slab(-10f, 10f, 0f, 2.5f));
            s.Add(new SpawnDef(-2f, 0.9f, 1));            // S1 単発

            // ---- B: ギャップ + チェックポイント ----
            h.Add(new Rect(10f, -1.6f, 4f, 1.2f));        // 棘（保険）
            g.Add(Slab(14f, 26f, 0f, 2.5f));
            c.Add(new Vector2(15f, 0.2f));                // CP1
            s.Add(new SpawnDef(20f, 0.9f, 1));           // S2

            // ---- C: 上り階段（単発を連続） ----
            g.Add(Slab(29f, 32f, 1.4f, 3.4f));            // gap 26..29 = 3
            s.Add(new SpawnDef(30.5f, 2.1f, 1));         // S3
            g.Add(Slab(35f, 38f, 2.8f, 4.8f));            // gap 3, 段差 1.4
            s.Add(new SpawnDef(36.5f, 3.5f, 1));         // S4
            g.Add(Slab(41f, 47f, 4.0f, 6f));             // gap 3, 段差 1.2（広め休憩）
            s.Add(new SpawnDef(43f, 4.7f, 1));           // S5
            s.Add(new SpawnDef(45.5f, 4.7f, 2));         // S6 ここで初めて「二段」アイテム
            c.Add(new Vector2(42f, 4.2f));               // CP2

            // ---- D: 二段ジャンプで横に広いギャップを越える ----
            h.Add(new Rect(47f, -1.6f, 8f, 1.4f));        // 谷の棘
            g.Add(Slab(55f, 64f, 4.0f, 6f));             // gap 47..55 = 8（単発では届かない）
            s.Add(new SpawnDef(59f, 4.7f, 2));           // S7
            c.Add(new Vector2(57f, 4.2f));               // CP3

            // ---- E: 二段で高く登る ----
            g.Add(Slab(66f, 69f, 8.4f, 0.8f));            // +4.4（要 二段）
            s.Add(new SpawnDef(67.5f, 9.1f, 2));         // S8
            g.Add(Slab(63f, 66f, 12.6f, 0.8f));           // +4.2
            s.Add(new SpawnDef(64.5f, 13.3f, 2));        // S9
            g.Add(Slab(68f, 75f, 16.4f, 0.9f));           // +3.8（広め休憩）
            s.Add(new SpawnDef(71f, 17.1f, 2));          // S10
            c.Add(new Vector2(69.5f, 16.6f));            // CP4

            // ---- F: 棘の谷を空中ジャンプで渡る ----
            h.Add(new Rect(74f, 12.0f, 24f, 1.0f));       // 谷の棘（本物の脅威、足場は上）
            g.Add(Slab(78f, 81f, 15.4f, 0.8f));           // gap 75..78 = 3, 下り 1
            s.Add(new SpawnDef(79.5f, 16.1f, 2));        // S11
            g.Add(Slab(86f, 89f, 16.6f, 0.8f));           // gap 81..86 = 5（要 二段）
            s.Add(new SpawnDef(87.5f, 17.3f, 2));        // S12
            g.Add(Slab(94f, 100f, 15.2f, 0.9f));          // gap 89..94 = 5（広め休憩）
            s.Add(new SpawnDef(97f, 15.9f, 2));          // S13
            c.Add(new Vector2(95f, 15.3f));              // CP5

            // ---- G: 降りてゴール ----
            g.Add(Slab(103f, 106f, 12.2f, 4f));           // gap 100..103 = 3, 下り 3
            s.Add(new SpawnDef(104.5f, 12.9f, 1));       // S14
            g.Add(Slab(109f, 112f, 8.8f, 4f));            // 下り 3.4
            s.Add(new SpawnDef(110.5f, 9.5f, 1));        // S15
            g.Add(Slab(115f, 125f, 6.0f, 5f));            // ゴール台
            h.Add(new Rect(112f, -1.6f, 3f, 1.4f));       // 最後の隙間の棘（保険）

            return new LevelData
            {
                playerStart = new Vector2(-7f, 1.5f),
                killY = -4f,
                ground = g,
                hazards = h,
                itemSpawners = s,
                checkpoints = c,
                goal = new Vector2(120f, 7.0f),
            };
        }
    }
}

using UnityEngine;

namespace JumpItemGame
{
    /// <summary>テラリア風ドット絵 HUD（IMGUI、Canvas 不要）。</summary>
    public class PixelHud : MonoBehaviour
    {
        int S => Mathf.Max(2, Mathf.RoundToInt(Screen.height / 300f));

        void OnGUI()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            int s = S;
            int pad = 4 * s;
            int line = PixelFont.Height(s);

            var charge = gm.PlayerCharge;
            int cur = charge != null ? charge.Charges : 0;
            int max = charge != null ? charge.Max : 3;

            // ---- パネル1: JUMP ストック ----
            int pip = 10 * s;
            int gap = 2 * s;
            int pipsW = max * pip + (max - 1) * gap;
            int inner1W = Mathf.Max(PixelFont.Width("JUMP", s), pipsW);
            var p1 = new Rect(pad, pad, inner1W + 2 * pad + 6 * s, line + pip + 3 * s + 2 * pad + 6 * s);
            PixelUI.Panel(p1, s);
            float x1 = p1.x + 3 * s + pad;
            float y1 = p1.y + 3 * s + pad;
            PixelFont.Draw(x1, y1, "JUMP", s, PixelUI.Ink);
            float pipsY = y1 + line + 3 * s;
            for (int i = 0; i < max; i++)
                PixelUI.ChargePip(new Rect(x1 + i * (pip + gap), pipsY, pip, pip), i < cur);

            // ---- パネル2: ミス数 ----
            int sk = 8 * s;
            string deaths = "" + gm.Deaths;
            var p2 = new Rect(pad, p1.yMax + 2 * s,
                sk + 3 * s + PixelFont.Width("X" + deaths, s) + 2 * pad + 6 * s,
                sk + 2 * pad + 6 * s);
            PixelUI.Panel(p2, s);
            float x2 = p2.x + 3 * s + pad;
            float y2 = p2.y + p2.height / 2f - sk / 2f;
            PixelUI.SkullIcon(new Rect(x2, y2, sk, sk), PixelUI.Ink);
            PixelFont.Draw(x2 + sk + 3 * s, y2 + (sk - line) / 2f, "X" + deaths, s, PixelUI.Ink);

            // ---- 右上: ステージ番号 ----
            string stage = $"STAGE {gm.Stage} / {gm.StageCount}";
            var pS = new Rect(Screen.width - pad - (PixelFont.Width(stage, s) + 2 * pad + 6 * s), pad,
                PixelFont.Width(stage, s) + 2 * pad + 6 * s, line + 2 * pad + 6 * s);
            PixelUI.Panel(pS, s);
            PixelFont.Draw(pS.x + 3 * s + pad, pS.y + 3 * s + pad, stage, s, PixelUI.Ink);

            // ---- パネル3: 操作説明 ----
            string help = "MOVE  A D     JUMP  SPACE     RESTART  R";
            var p3 = new Rect(pad, Screen.height - pad - (line + 2 * pad + 6 * s),
                PixelFont.Width(help, s) + 2 * pad + 6 * s, line + 2 * pad + 6 * s);
            PixelUI.Panel(p3, s);
            PixelFont.Draw(p3.x + 3 * s + pad, p3.y + 3 * s + pad, help, s, PixelUI.Ink);

            if (cur == 0)
            {
                string hint = "NO JUMP - GRAB AN ITEM";
                PixelFont.Draw(Screen.width / 2f, pad * 2, hint, s, PixelUI.Gold, PixelFont.Align.Center);
            }

            // ---- クリア ----
            if (gm.Won)
            {
                PixelUI.Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0f, 0f, 0f, 0.55f));
                int bs = s + 1;
                bool more = gm.HasNextStage;
                string t = more ? $"STAGE {gm.Stage} CLEAR!" : "ALL CLEAR!";
                string sub = more ? $"PRESS  SPACE  FOR  STAGE {gm.Stage + 1}" : "PRESS  SPACE  TO  REPLAY";
                var wp = new Rect(0, 0, Mathf.Max(PixelFont.Width(t, bs), PixelFont.Width(sub, s)) + 20 * bs, 40 * bs);
                wp.center = new Vector2(Screen.width / 2f, Screen.height / 2f);
                PixelUI.Panel(wp, bs);
                PixelFont.Draw(wp.center.x, wp.y + 6 * bs, t, bs, PixelUI.Gold, PixelFont.Align.Center);
                PixelFont.Draw(wp.center.x, wp.y + 6 * bs + PixelFont.Height(bs) + 6 * bs,
                    "DEATHS  " + gm.Deaths, s, PixelUI.Ink, PixelFont.Align.Center);
                PixelFont.Draw(wp.center.x, wp.yMax - 6 * bs - PixelFont.Height(s),
                    sub, s, PixelUI.Ink, PixelFont.Align.Center);
            }
        }
    }
}

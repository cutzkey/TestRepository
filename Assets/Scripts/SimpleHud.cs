using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// UI はこだわらない指定なので IMGUI で最小限。Canvas 不要。
    /// ジャンプ権の有無、死亡数、操作説明、クリア表示だけ。
    /// </summary>
    public class SimpleHud : MonoBehaviour
    {
        GUIStyle _big;
        GUIStyle _mid;
        GUIStyle _center;

        void EnsureStyles()
        {
            if (_big != null) return;
            _big = new GUIStyle { fontSize = 26, fontStyle = FontStyle.Bold };
            _big.normal.textColor = Color.white;
            _mid = new GUIStyle { fontSize = 16 };
            _mid.normal.textColor = new Color(0.85f, 0.85f, 0.85f);
            _center = new GUIStyle { fontSize = 44, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            _center.normal.textColor = Color.white;
        }

        void OnGUI()
        {
            EnsureStyles();
            var gm = GameManager.Instance;

            GUILayout.BeginArea(new Rect(16, 12, 460, 150));

            bool has = gm != null && gm.PlayerCharge != null && gm.PlayerCharge.HasCharge;
            var prev = GUI.color;
            GUI.color = has ? new Color(1f, 0.9f, 0.25f) : new Color(0.6f, 0.6f, 0.6f);
            GUILayout.Label(has ? "JUMP ● READY" : "JUMP ○ ないよ（アイテムを取れ）", _big);
            GUI.color = prev;

            GUILayout.Space(4);
            GUILayout.Label("移動: A / D  または  ←/→        ジャンプ: Space / ↑ / W", _mid);
            GUILayout.Label("リスタート: R", _mid);
            if (gm != null) GUILayout.Label($"ミス: {gm.Deaths}", _mid);

            GUILayout.EndArea();

            if (gm != null && gm.Won)
            {
                GUI.Label(new Rect(0, Screen.height * 0.5f - 60, Screen.width, 60), "STAGE CLEAR!", _center);
                var s = new GUIStyle(_mid) { alignment = TextAnchor.MiddleCenter, fontSize = 20 };
                GUI.Label(new Rect(0, Screen.height * 0.5f + 6, Screen.width, 30), $"ミス {gm.Deaths} 回    ―    R でもう一度", s);
            }
        }
    }
}

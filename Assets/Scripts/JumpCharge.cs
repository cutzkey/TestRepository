using System;
using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// プレイヤーが持つ「ジャンプ回数」ストック。ゲームの中心となる状態。
    ///   ・アイテム入手で 1〜3 個付与（アイテムの種類による）
    ///   ・ジャンプ1回で 1 消費（地上ジャンプ・空中ジャンプ共通）
    ///   ・2 個以上持っていれば空中でもう一度跳べる = 二段ジャンプ
    /// 接地ではストックは減らない（アイテムを取り直す必要はない）。ミス時のみクリア。
    /// </summary>
    public class JumpCharge : MonoBehaviour
    {
        [SerializeField] int max = 3;

        public int Charges { get; private set; }
        public int Max => max;
        public bool HasCharge => Charges > 0;

        /// <summary>付与・消費・クリアのたびに発火（HUD 更新用）。</summary>
        public event Action Changed;

        /// <summary>アイテム入手。今より多ければ引き上げる（少ないアイテムで上書きしない）。</summary>
        public bool Grant(int amount)
        {
            int target = Mathf.Clamp(Mathf.Max(Charges, amount), 0, max);
            if (target == Charges) return false;
            Charges = target;
            Changed?.Invoke();
            return true;
        }

        public bool TryConsume()
        {
            if (Charges <= 0) return false;
            Charges--;
            Changed?.Invoke();
            return true;
        }

        public void Clear()
        {
            if (Charges == 0) return;
            Charges = 0;
            Changed?.Invoke();
        }
    }
}

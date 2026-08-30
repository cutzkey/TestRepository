using System;
using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// プレイヤーが「ジャンプできる権利」を1つだけ保持する。
    /// アイテム入手で付与、ジャンプで消費。ゲームの中心となる状態。
    /// </summary>
    public class JumpCharge : MonoBehaviour
    {
        public bool HasCharge { get; private set; }

        /// <summary>付与・消費・クリアのたびに発火（HUD 更新用）。</summary>
        public event Action Changed;

        public bool TryConsume()
        {
            if (!HasCharge) return false;
            HasCharge = false;
            Changed?.Invoke();
            return true;
        }

        /// <summary>すでに持っていれば false（アイテムを無駄に消費させない）。</summary>
        public bool Grant()
        {
            if (HasCharge) return false;
            HasCharge = true;
            Changed?.Invoke();
            return true;
        }

        public void Clear()
        {
            if (!HasCharge) return;
            HasCharge = false;
            Changed?.Invoke();
        }
    }
}

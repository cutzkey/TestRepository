using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// 一定位置にジャンプアイテムを生成する。
    /// プレイヤーが接地するたびに GameManager から Refill() が呼ばれ、空なら再生成する。
    /// </summary>
    public class ItemSpawner : MonoBehaviour
    {
        public float respawnDelay = 0.35f;

        JumpItem _current;
        float _refillAt = -1f;

        public bool IsEmpty => _current == null;

        void OnEnable()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.RegisterSpawner(this);
        }

        void Start()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.RegisterSpawner(this);
            SpawnNow();
        }

        void Update()
        {
            if (_refillAt >= 0f && Time.time >= _refillAt)
            {
                _refillAt = -1f;
                SpawnNow();
            }
        }

        /// <summary>アイテムが取られた。</summary>
        public void NotifyItemTaken()
        {
            _current = null;
        }

        /// <summary>接地トリガー。空なら遅延後に再生成を予約する。</summary>
        public void Refill()
        {
            if (!IsEmpty || _refillAt >= 0f) return;
            _refillAt = Time.time + respawnDelay;
        }

        /// <summary>即時再生成（初期化・リスポーン時）。</summary>
        public void SpawnNow()
        {
            _refillAt = -1f;
            if (!IsEmpty) return;
            _current = PrimitiveFactory.CreateJumpItem(transform.position, transform);
            _current.Owner = this;
        }

        public void ClearItem()
        {
            if (_current != null) Destroy(_current.gameObject);
            _current = null;
            _refillAt = -1f;
        }

        void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.85f, 0.2f, 0.9f);
            Gizmos.DrawWireSphere(transform.position, 0.35f);
        }
    }
}

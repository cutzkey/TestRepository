using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// 一定位置にジャンプアイテムを生成する。amount = 付与するストック数（1..3）。
    /// プレイヤーが接地するたびに GameManager から Refill() が呼ばれ、空なら再生成する。
    /// </summary>
    public class ItemSpawner : MonoBehaviour
    {
        public int amount = 1;
        public float respawnDelay = 0.35f;

        JumpItem _current;
        float _refillAt = -1f;

        public bool IsEmpty => _current == null;

        void OnEnable()
        {
            if (GameManager.Instance != null) GameManager.Instance.RegisterSpawner(this);
        }

        void Start()
        {
            if (GameManager.Instance != null) GameManager.Instance.RegisterSpawner(this);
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

        public void NotifyItemTaken() => _current = null;

        /// <summary>接地トリガー。空なら遅延後に再生成を予約。</summary>
        public void Refill()
        {
            if (!IsEmpty || _refillAt >= 0f) return;
            _refillAt = Time.time + respawnDelay;
        }

        public void SpawnNow()
        {
            _refillAt = -1f;
            if (!IsEmpty) return;
            _current = PrimitiveFactory.CreateJumpItem(transform.position, transform, amount);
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
            Gizmos.color = amount >= 3 ? new Color(0.55f, 0.8f, 1f)
                        : amount == 2 ? new Color(1f, 0.82f, 0.25f)
                        : new Color(0.45f, 0.95f, 0.55f);
            Gizmos.DrawWireSphere(transform.position, 0.4f);
        }
    }
}

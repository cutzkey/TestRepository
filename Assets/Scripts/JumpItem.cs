using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// 入手するとジャンプストックを grantAmount 個まで補充するアイテム。
    /// 2 個以上のアイテムを取れば二段ジャンプが可能になる。
    /// すでに同数以上持っている場合は消費されず残る。
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class JumpItem : MonoBehaviour
    {
        public int grantAmount = 1;
        public ItemSpawner Owner { get; set; }

        [Header("演出")]
        public float bobAmplitude = 0.16f;
        public float bobFrequency = 1.9f;
        public float spinSpeed = 90f;

        Transform _pips;
        Vector3 _basePos;
        float _seed;

        void Start()
        {
            _basePos = transform.position;
            _seed = Random.value * 10f;
            _pips = transform.Find("Pips");
            GetComponent<Collider2D>().isTrigger = true;
        }

        void Update()
        {
            float t = Time.time + _seed;
            transform.position = _basePos + Vector3.up * (Mathf.Sin(t * bobFrequency * Mathf.PI) * bobAmplitude);
            var gem = transform.Find("Gem");
            if (gem != null) gem.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 2f) * 12f);
            if (_pips != null) _pips.localRotation = Quaternion.Euler(0, 0, -t * spinSpeed);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var charge = other.GetComponentInParent<JumpCharge>();
            if (charge == null) return;
            if (!charge.Grant(grantAmount)) return; // 既に十分持っている → 取らせない

            var c = GetComponentInChildren<SpriteRenderer>();
            PuffEffect.Spawn(transform.position, 10, c != null ? c.color : Color.white, 1.6f, 2f);
            if (Owner != null) Owner.NotifyItemTaken();
            Destroy(gameObject);
        }
    }
}

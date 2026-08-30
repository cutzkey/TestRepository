using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// 入手するとジャンプ権（JumpCharge）を1つ付与するアイテム。
    /// すでに所持している場合は消費されず残る。
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class JumpItem : MonoBehaviour
    {
        public ItemSpawner Owner { get; set; }

        [Header("演出")]
        public float bobAmplitude = 0.18f;
        public float bobFrequency = 2.2f;
        public float spinSpeed = 120f;

        Vector3 _basePos;
        float _seed;

        void Start()
        {
            _basePos = transform.position;
            _seed = Random.value * 10f;
            var col = GetComponent<Collider2D>();
            col.isTrigger = true;
        }

        void Update()
        {
            float t = Time.time + _seed;
            transform.position = _basePos + Vector3.up * (Mathf.Sin(t * bobFrequency * Mathf.PI) * bobAmplitude);
            transform.Rotate(0f, 0f, spinSpeed * Time.deltaTime);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            var charge = other.GetComponentInParent<JumpCharge>();
            if (charge == null) return;
            if (!charge.Grant()) return; // 既に所持 → 取らせない

            if (Owner != null) Owner.NotifyItemTaken();
            Destroy(gameObject);
        }
    }
}

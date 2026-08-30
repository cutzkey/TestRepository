using UnityEngine;

namespace JumpItemGame
{
    /// <summary>プレイヤーを滑らかに追従。進行方向を先読み。着地などで軽く揺れる。</summary>
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public float smoothTime = 0.16f;
        public float yOffset = 1.6f;
        public float minY = 2.5f;

        Vector3 _vel;
        Transform _boundTarget;
        Rigidbody2D _targetBody;
        float _shake;
        float _seed;

        void Awake() => _seed = Random.value * 100f;

        public void AddShake(float amount) => _shake = Mathf.Clamp01(_shake + amount);

        void LateUpdate()
        {
            if (target == null) return;

            if (target != _boundTarget)
            {
                _boundTarget = target;
                _targetBody = target.GetComponent<Rigidbody2D>();
            }

            float lookAhead = 0f;
            if (_targetBody != null)
                lookAhead = Mathf.Clamp(_targetBody.linearVelocity.x * 0.25f, -2f, 2f);

            Vector3 desired = new Vector3(
                target.position.x + lookAhead,
                Mathf.Max(target.position.y + yOffset, minY),
                transform.position.z);

            Vector3 pos = Vector3.SmoothDamp(transform.position, desired, ref _vel, smoothTime);

            if (_shake > 0.001f)
            {
                _shake = Mathf.MoveTowards(_shake, 0f, Time.deltaTime * 1.8f);
                float mag = _shake * _shake * 0.6f;
                float t = Time.time * 32f;
                pos.x += (Mathf.PerlinNoise(_seed, t) - 0.5f) * 2f * mag;
                pos.y += (Mathf.PerlinNoise(_seed + 10f, t) - 0.5f) * 2f * mag;
            }

            transform.position = pos;
        }
    }
}

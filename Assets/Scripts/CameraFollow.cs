using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// プラットフォーマー向けの追従カメラ。
    ///   ・横：進行方向に穏やかな先読み（イージング。急な切り返しでもガタつかない）
    ///   ・縦：接地している足場の高さにアンカー。ジャンプの弧では上下しない
    ///        （空中はデッドゾーンを超えたぶんだけ追う）
    ///   ・ステージ切替時はスナップ。着地・被弾で軽く揺れる
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public PlayerController2D player;

        [Header("横")]
        public float lookAhead = 2.4f;
        public float lookAheadEase = 2.5f;   // 先読み量の追従速度
        public float xSmooth = 0.22f;

        [Header("縦")]
        public float yOffset = 1.4f;
        public float minY = 2.0f;
        public float upDeadzone = 2.6f;      // 空中でこれ以上「上」に行くと追う
        public float downDeadzone = 3.2f;
        public float ySmoothGround = 0.28f;
        public float ySmoothAir = 0.45f;

        float _lookX;
        float _anchorY;
        Vector2 _vel;
        float _shake, _seed;
        bool _snap = true;
        Transform _bound;

        void Awake() => _seed = Random.value * 100f;

        public void AddShake(float amount) => _shake = Mathf.Clamp01(_shake + amount);
        public void Snap() => _snap = true;

        void LateUpdate()
        {
            if (target == null) return;
            float dt = Time.deltaTime;

            if (target != _bound)
            {
                _bound = target;
                _snap = true;
            }

            // --- 縦アンカー ---
            bool grounded = player != null && player.Grounded;
            if (grounded || _snap)
            {
                _anchorY = Mathf.Lerp(_anchorY, target.position.y, _snap ? 1f : 1f - Mathf.Exp(-8f * dt));
            }
            else
            {
                float dy = target.position.y - _anchorY;
                if (dy > upDeadzone) _anchorY += dy - upDeadzone;
                else if (dy < -downDeadzone) _anchorY += dy + downDeadzone;
            }

            // --- 横先読み ---
            int dir = player != null ? player.Facing : 0;
            float targetLook = dir * lookAhead;
            _lookX = _snap ? targetLook : Mathf.Lerp(_lookX, targetLook, 1f - Mathf.Exp(-lookAheadEase * dt));

            Vector3 desired = new Vector3(
                target.position.x + _lookX,
                Mathf.Max(_anchorY + yOffset, minY),
                transform.position.z);

            Vector3 pos;
            if (_snap)
            {
                pos = desired;
                _vel = Vector2.zero;
                _snap = false;
            }
            else
            {
                float x = Mathf.SmoothDamp(transform.position.x, desired.x, ref _vel.x, xSmooth);
                float ySmooth = grounded ? ySmoothGround : ySmoothAir;
                float y = Mathf.SmoothDamp(transform.position.y, desired.y, ref _vel.y, ySmooth);
                pos = new Vector3(x, y, desired.z);
            }

            if (_shake > 0.001f)
            {
                _shake = Mathf.MoveTowards(_shake, 0f, dt * 2.2f);
                float mag = _shake * _shake * 0.4f;
                float t = Time.time * 34f;
                pos.x += (Mathf.PerlinNoise(_seed, t) - 0.5f) * 2f * mag;
                pos.y += (Mathf.PerlinNoise(_seed + 10f, t) - 0.5f) * 2f * mag;
            }

            transform.position = pos;
        }
    }
}

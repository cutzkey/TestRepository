using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// 2D 横移動 + ジャンプ。ジャンプは「JumpCharge を所持している」かつ「接地中（コヨーテ含む）」のときだけ。
    /// 接地した瞬間に GameManager へ通知し、アイテム再生成のトリガーにする。
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(JumpCharge))]
    public class PlayerController2D : MonoBehaviour
    {
        [Header("移動")]
        public float moveSpeed = 7.5f;
        public float acceleration = 90f;
        public float airAcceleration = 45f;

        [Header("ジャンプ")]
        public float jumpVelocity = 15f;
        public float gravityScale = 3.8f;
        public float fallGravityMultiplier = 1.5f;   // 下降時は重力を強めてキビキビ
        public float lowJumpMultiplier = 2.2f;        // ボタンを離したら早めに落下
        public float maxFallSpeed = 26f;
        public float coyoteTime = 0.08f;
        public float jumpBufferTime = 0.10f;

        [Header("接地判定")]
        public LayerMask groundMask;
        public float feetOffset = -0.55f;
        public float feetRadius = 0.18f;

        Rigidbody2D _rb;
        JumpCharge _charge;
        SpriteRenderer _sprite;

        bool _grounded;
        bool _wasGrounded;
        float _coyoteCounter;
        float _jumpBufferCounter;
        float _defaultGravity;

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _charge = GetComponent<JumpCharge>();
            _sprite = GetComponentInChildren<SpriteRenderer>();
            _rb.gravityScale = gravityScale;
            _rb.freezeRotation = true;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _defaultGravity = gravityScale;
        }

        void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.InputLocked)
                return;

            if (GameInput.JumpPressed)
                _jumpBufferCounter = jumpBufferTime;
            else
                _jumpBufferCounter -= Time.deltaTime;

            // 見た目の向き
            float x = GameInput.MoveX;
            if (_sprite != null && Mathf.Abs(x) > 0.01f)
                _sprite.flipX = x < 0f;

            // 落下死
            if (GameManager.Instance != null && transform.position.y < GameManager.Instance.KillY)
                GameManager.Instance.KillPlayer();
        }

        void FixedUpdate()
        {
            bool locked = GameManager.Instance != null && GameManager.Instance.InputLocked;

            _wasGrounded = _grounded;
            _grounded = Physics2D.OverlapCircle(FeetPosition, feetRadius, groundMask) && _rb.linearVelocity.y <= 0.01f;

            if (_grounded)
                _coyoteCounter = coyoteTime;
            else
                _coyoteCounter -= Time.fixedDeltaTime;

            // 着地した瞬間 → アイテム再生成トリガー
            if (_grounded && !_wasGrounded && GameManager.Instance != null)
                GameManager.Instance.NotifyPlayerLanded();

            float targetX = locked ? 0f : GameInput.MoveX * moveSpeed;
            float accel = _grounded ? acceleration : airAcceleration;
            float newX = Mathf.MoveTowards(_rb.linearVelocity.x, targetX, accel * Time.fixedDeltaTime);
            _rb.linearVelocity = new Vector2(newX, _rb.linearVelocity.y);

            TryJump(locked);
            ApplyBetterGravity();

            if (_rb.linearVelocity.y < -maxFallSpeed)
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, -maxFallSpeed);
        }

        void TryJump(bool locked)
        {
            if (locked) return;
            if (_jumpBufferCounter <= 0f) return;
            if (_coyoteCounter <= 0f) return;      // 接地（またはコヨーテ）中のみ
            if (!_charge.TryConsume()) return;     // アイテムを持っていなければ跳べない

            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpVelocity);
            _jumpBufferCounter = 0f;
            _coyoteCounter = 0f;
        }

        void ApplyBetterGravity()
        {
            if (_rb.linearVelocity.y < -0.01f)
                _rb.gravityScale = _defaultGravity * fallGravityMultiplier;
            else if (_rb.linearVelocity.y > 0.01f && !GameInput.JumpHeld)
                _rb.gravityScale = _defaultGravity * lowJumpMultiplier;
            else
                _rb.gravityScale = _defaultGravity;
        }

        Vector2 FeetPosition => (Vector2)transform.position + Vector2.up * feetOffset;

        public void ResetMotion()
        {
            _rb.linearVelocity = Vector2.zero;
            _jumpBufferCounter = 0f;
            _coyoteCounter = 0f;
            _rb.gravityScale = _defaultGravity;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere((Vector2)transform.position + Vector2.up * feetOffset, feetRadius);
        }
    }
}

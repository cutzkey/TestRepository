using UnityEngine;

namespace JumpItemGame
{
    /// <summary>
    /// ジャンプ感を作り込んだ 2D プレイヤー。
    ///   ・地上ジャンプ：接地 or コヨーテ中 + ストック>0
    ///   ・空中ジャンプ（二段）：空中 + ストック>0（1回ごとに 1 消費）
    ///   ・可変ジャンプ高 / 頂点でのふわっと（apex hang）/ 速い落下 / 先行入力 / コヨーテ
    ///   ・スクワッシュ&ストレッチ、着地の砂ぼこりとカメラ揺れ
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(JumpCharge))]
    public class PlayerController2D : MonoBehaviour
    {
        [Header("移動")]
        public float moveSpeed = 8f;
        public float groundAccel = 110f;
        public float airAccel = 65f;

        [Header("ジャンプ")]
        public float jumpVelocity = 15.5f;
        public float airJumpVelocity = 14f;
        public float gravityScale = 3.6f;
        public float fallGravityMult = 1.7f;
        public float lowJumpMult = 2.6f;      // ボタンを離すと即失速
        public float apexThreshold = 3.2f;    // この縦速度以下で頂点扱い
        public float apexGravityMult = 0.45f; // 頂点でふわっと
        public float apexHangBonus = 1.12f;   // 頂点での横移動ちょいブースト
        public float maxFallSpeed = 27f;
        public float coyoteTime = 0.09f;
        public float jumpBufferTime = 0.12f;

        [Header("接地判定")]
        public LayerMask groundMask;
        public Vector2 feetSize = new Vector2(0.66f, 0.16f);
        public float feetOffset = -0.56f;

        Rigidbody2D _rb;
        JumpCharge _charge;
        CatAnimator _cat;
        CameraFollow _cam;

        bool _grounded, _wasGrounded;
        public bool Grounded => _grounded;
        public int Facing => _facing;

        float _coyote, _buffer;
        float _defaultGravity;
        bool _jumpCut;            // 上昇中にボタンが離された
        float _fallSpeedPrev;
        int _facing = 1;

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _charge = GetComponent<JumpCharge>();
            _cat = GetComponentInChildren<CatAnimator>();
            _rb.gravityScale = gravityScale;
            _rb.freezeRotation = true;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _defaultGravity = gravityScale;
        }

        void Start()
        {
            _cam = Camera.main != null ? Camera.main.GetComponent<CameraFollow>() : null;
        }

        void Update()
        {
            bool locked = GameManager.Instance != null && GameManager.Instance.InputLocked;

            if (!locked && GameInput.JumpPressed) _buffer = jumpBufferTime;
            else _buffer -= Time.deltaTime;

            float moveX = locked ? 0f : GameInput.MoveX;
            if (Mathf.Abs(moveX) > 0.05f) _facing = moveX < 0f ? -1 : 1;

            if (GameManager.Instance != null && transform.position.y < GameManager.Instance.KillY)
                GameManager.Instance.KillPlayer();

            // 見た目の状態
            if (_cat != null)
            {
                _cat.SetFacing(_facing);
                CatState st = !_grounded
                    ? (_rb.linearVelocity.y > 0.5f ? CatState.Jump : CatState.Fall)
                    : (Mathf.Abs(_rb.linearVelocity.x) > 0.6f ? CatState.Run : CatState.Idle);
                _cat.Tick(st, Mathf.Abs(_rb.linearVelocity.x) / moveSpeed, _rb.linearVelocity.y);
            }
        }

        void FixedUpdate()
        {
            bool locked = GameManager.Instance != null && GameManager.Instance.InputLocked;
            float dt = Time.fixedDeltaTime;

            _wasGrounded = _grounded;
            Vector2 feet = (Vector2)transform.position + Vector2.up * feetOffset;
            _grounded = Physics2D.OverlapBox(feet, feetSize, 0f, groundMask) && _rb.linearVelocity.y <= 0.05f;

            if (_grounded) _coyote = coyoteTime;
            else _coyote -= dt;

            HandleLanding();

            // 横移動
            float target = locked ? 0f : GameInput.MoveX * moveSpeed;
            bool apex = !_grounded && Mathf.Abs(_rb.linearVelocity.y) < apexThreshold;
            if (apex) target *= apexHangBonus;
            float accel = _grounded ? groundAccel : airAccel;
            float vx = Mathf.MoveTowards(_rb.linearVelocity.x, target, accel * dt);
            _rb.linearVelocity = new Vector2(vx, _rb.linearVelocity.y);

            if (!locked) TryJump();
            ApplyGravity(apex);

            if (_rb.linearVelocity.y < -maxFallSpeed)
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, -maxFallSpeed);

            _fallSpeedPrev = _rb.linearVelocity.y;
        }

        void HandleLanding()
        {
            if (!_grounded || _wasGrounded) return;

            float impactSpeed = Mathf.Max(0f, -_fallSpeedPrev);
            float impact01 = Mathf.Clamp01(impactSpeed / 22f);

            _cat?.Land(0.35f + impact01);
            if (impact01 > 0.12f)
            {
                PuffEffect.Spawn((Vector2)transform.position + Vector2.up * feetOffset,
                    Mathf.RoundToInt(3 + impact01 * 6), new Color(0.72f, 0.66f, 0.52f), 1f, 14f);
                _cam?.AddShake(impact01 * 0.5f);
            }

            if (GameManager.Instance != null) GameManager.Instance.NotifyPlayerLanded();
        }

        void TryJump()
        {
            if (_buffer <= 0f || !_charge.HasCharge) return;

            bool canGround = _grounded || _coyote > 0f;
            if (canGround)
            {
                if (!_charge.TryConsume()) return;
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpVelocity);
                _buffer = 0f; _coyote = 0f; _jumpCut = false;
                PuffEffect.Spawn((Vector2)transform.position + Vector2.up * feetOffset, 4,
                    new Color(0.72f, 0.66f, 0.52f), 0.8f, 12f);
            }
            else // 空中ジャンプ（二段）
            {
                if (!_charge.TryConsume()) return;
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, airJumpVelocity);
                _buffer = 0f; _jumpCut = false;
                _cat?.AirJump();
                PuffEffect.Spawn(transform.position, 8, new Color(0.85f, 0.9f, 1f), 1.4f, 4f);
            }
        }

        void ApplyGravity(bool apex)
        {
            float vy = _rb.linearVelocity.y;

            if (vy > 0.05f && !GameInput.JumpHeld) _jumpCut = true;

            if (_grounded)
                _rb.gravityScale = _defaultGravity;
            else if (vy > 0.05f && _jumpCut)
                _rb.gravityScale = _defaultGravity * lowJumpMult;
            else if (apex)
                _rb.gravityScale = _defaultGravity * apexGravityMult;
            else if (vy < -0.05f)
                _rb.gravityScale = _defaultGravity * fallGravityMult;
            else
                _rb.gravityScale = _defaultGravity;
        }

        public void ResetMotion()
        {
            _rb.linearVelocity = Vector2.zero;
            _buffer = 0f; _coyote = 0f; _jumpCut = false;
            _rb.gravityScale = _defaultGravity;
            _grounded = _wasGrounded = false;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube((Vector2)transform.position + Vector2.up * feetOffset, feetSize);
        }
    }
}

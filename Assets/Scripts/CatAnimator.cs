using UnityEngine;

namespace JumpItemGame
{
    public enum CatState { Idle, Run, Jump, Fall }

    /// <summary>
    /// 猫型プレイヤーの手続きアニメーション。ドット絵パーツを組み上げ、
    /// 脚の運び・尻尾の揺れ・耳・瞬き・スクワッシュ&ストレッチを毎フレーム計算する。
    /// </summary>
    public class CatAnimator : MonoBehaviour
    {
        static readonly Color Fur     = new Color32(0xE9, 0xA1, 0x5C, 0xFF);
        static readonly Color FurDark = new Color32(0xC4, 0x79, 0x39, 0xFF);
        static readonly Color FurFar  = new Color32(0xC8, 0x86, 0x50, 0xFF);
        static readonly Color Belly   = new Color32(0xF7, 0xE6, 0xC9, 0xFF);
        static readonly Color Pink    = new Color32(0xE8, 0x89, 0x9E, 0xFF);
        static readonly Color Ink     = new Color32(0x25, 0x21, 0x2C, 0xFF);

        Transform _spinNode;              // 空中ジャンプの回転
        Transform _pivot;                 // スクワッシュ & ストレッチ
        Transform _body, _head, _eye, _earL, _earR;
        Transform _legFrontFar, _legBackFar, _legFront, _legBack;
        Transform _tail0, _tail1, _tail2;

        Vector2 _squash = Vector2.one;
        float _animT;
        float _land;          // 着地スクワッシュ 0..1
        float _spin;          // 空中ジャンプの回転（度）
        float _blinkTimer = 2f;
        float _blink;         // 0..1（1 = 閉じ）

        CatState _state = CatState.Idle;
        int _facing = 1;
        float _speed01;
        float _vy;

        void Awake() => BuildRig();

        // ---------- 構築 ----------

        Transform Limb(Transform parent, string name, float w, float h, Color c, int order, Vector2 hip)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(parent, false);
            pivot.localPosition = hip;
            var spr = PixelArt.Part(pivot, name + "_s",
                PixelArt.RoundRect(Mathf.RoundToInt(w * 64), Mathf.RoundToInt(h * 64), Mathf.RoundToInt(Mathf.Min(w, h) * 22), (Color32)c, 64),
                c, order, new Vector3(0f, -h / 2f, 0f));
            spr.name = name + "_s";
            return pivot;
        }

        Transform Blob(Transform parent, string name, float w, float h, Color c, int order, Vector2 pos, bool ellipse = true)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            var sprite = ellipse
                ? PixelArt.Ellipse(Mathf.RoundToInt(w * 64), Mathf.RoundToInt(h * 64), (Color32)c, 64)
                : PixelArt.RoundRect(Mathf.RoundToInt(w * 64), Mathf.RoundToInt(h * 64), Mathf.RoundToInt(Mathf.Min(w, h) * 20), (Color32)c, 64);
            PixelArt.AttachSprite(t.gameObject, sprite, c, order);
            return t;
        }

        void BuildRig()
        {
            _spinNode = new GameObject("Spin").transform;
            _spinNode.SetParent(transform, false);
            _pivot = new GameObject("Pivot").transform;
            _pivot.SetParent(_spinNode, false);

            // 奥側の脚（暗め）
            _legBackFar  = Limb(_pivot, "LegBackFar",  0.17f, 0.34f, FurFar, 3, new Vector2(-0.30f, -0.16f));
            _legFrontFar = Limb(_pivot, "LegFrontFar", 0.17f, 0.34f, FurFar, 3, new Vector2( 0.24f, -0.16f));

            // 尻尾（根元→先端）
            _tail0 = Limb(_pivot, "Tail0", 0.17f, 0.30f, FurDark, 4, new Vector2(-0.46f, 0.02f));
            _tail1 = Limb(_tail0, "Tail1", 0.15f, 0.26f, Fur,     4, new Vector2(0f, -0.28f));
            _tail2 = Limb(_tail1, "Tail2", 0.12f, 0.22f, Belly,   4, new Vector2(0f, -0.24f));

            // 胴
            _body = Blob(_pivot, "Body", 0.95f, 0.62f, Fur, 10, new Vector2(0f, 0f), ellipse: false);
            Blob(_body, "Haunch", 0.6f, 0.62f, Fur, 9, new Vector2(-0.34f, 0.0f));
            Blob(_body, "Belly", 0.66f, 0.34f, Belly, 11, new Vector2(0.06f, -0.16f));
            Blob(_body, "Stripe1", 0.30f, 0.09f, FurDark, 12, new Vector2(-0.02f, 0.17f), ellipse: false);
            Blob(_body, "Stripe2", 0.22f, 0.08f, FurDark, 12, new Vector2(0.22f, 0.13f), ellipse: false);

            // 手前の脚
            _legBack  = Limb(_pivot, "LegBack",  0.18f, 0.36f, Fur, 11, new Vector2(-0.24f, -0.16f));
            _legFront = Limb(_pivot, "LegFront", 0.18f, 0.36f, Fur, 12, new Vector2( 0.30f, -0.16f));

            // 頭
            _head = Blob(_pivot, "Head", 0.52f, 0.48f, Fur, 13, new Vector2(0.50f, 0.26f), ellipse: false);
            _earL = Limb(_head, "EarL", 0.24f, 0.24f, Fur, 12, new Vector2(-0.10f, 0.20f));
            _earR = Limb(_head, "EarR", 0.24f, 0.24f, Fur, 12, new Vector2( 0.14f, 0.22f));
            Blob(_earL, "EarInL", 0.12f, 0.12f, Pink, 13, new Vector2(0f, -0.12f));
            Blob(_earR, "EarInR", 0.12f, 0.12f, Pink, 13, new Vector2(0f, -0.12f));
            Blob(_head, "Muzzle", 0.30f, 0.22f, Belly, 14, new Vector2(0.16f, -0.12f));
            Blob(_head, "Nose", 0.07f, 0.06f, Pink, 15, new Vector2(0.25f, -0.10f), ellipse: false);
            _eye = Blob(_head, "Eye", 0.10f, 0.12f, Ink, 15, new Vector2(0.10f, 0.04f));
            Blob(_head, "Cheek", 0.24f, 0.06f, FurDark, 13, new Vector2(0.02f, -0.02f), ellipse: false);

            _earL.localRotation = Quaternion.Euler(0, 0, 14f);
            _earR.localRotation = Quaternion.Euler(0, 0, -12f);
        }

        // ---------- 駆動 ----------

        public void SetFacing(int facing)
        {
            if (facing != 0) _facing = facing;
        }

        public void Tick(CatState state, float speed01, float vy)
        {
            _state = state;
            _speed01 = Mathf.Clamp01(speed01);
            _vy = vy;
        }

        public void Land(float impact01)
        {
            _land = Mathf.Clamp01(impact01);
        }

        public void AirJump()
        {
            _spin = 360f * _facing; // 1回転
            _land = 0f;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            _animT += dt;
            transform.localScale = new Vector3(_facing, 1f, 1f);

            _land = Mathf.MoveTowards(_land, 0f, dt * 3.5f);
            _spin = Mathf.MoveTowards(_spin, 0f, dt * 900f);

            UpdateSquash(dt);
            UpdateTail(dt);
            UpdateLegs();
            UpdateHeadEars(dt);

            _spinNode.localRotation = Quaternion.Euler(0, 0, _spin);
        }

        void UpdateSquash(float dt)
        {
            Vector2 target = Vector2.one;
            if (_state == CatState.Jump)
            {
                float k = Mathf.Clamp01(_vy / 16f) * 0.16f;
                target = new Vector2(1f - k, 1f + k);
            }
            else if (_state == CatState.Fall)
            {
                float k = Mathf.Clamp01(-_vy / 20f) * 0.10f;
                target = new Vector2(1f + k, 1f - k);
            }
            if (_land > 0.01f)
                target = new Vector2(1f + 0.35f * _land, 1f - 0.35f * _land);

            _squash = Vector2.Lerp(_squash, target, 1f - Mathf.Exp(-16f * dt));
            _pivot.localScale = new Vector3(_squash.x, _squash.y, 1f);
        }

        void UpdateTail(float dt)
        {
            float baseCurl, wag;
            switch (_state)
            {
                case CatState.Run:
                    baseCurl = 20f; wag = Mathf.Sin(_animT * 14f) * 10f; break;
                case CatState.Jump:
                    baseCurl = -35f; wag = Mathf.Sin(_animT * 6f) * 6f; break;
                case CatState.Fall:
                    baseCurl = 40f; wag = Mathf.Sin(_animT * 8f) * 8f; break;
                default:
                    baseCurl = 12f; wag = Mathf.Sin(_animT * 2.2f) * 14f; break;
            }
            SetZ(_tail0, 150f + baseCurl + wag, dt, 10f);
            SetZ(_tail1, -30f + wag * 1.2f, dt, 10f);
            SetZ(_tail2, -24f + wag * 1.4f, dt, 10f);
        }

        void UpdateLegs()
        {
            float f, b, ff, bf;
            if (_state == CatState.Run)
            {
                float c = _animT * (10f + _speed01 * 10f);
                float amp = 32f + _speed01 * 16f;
                f = Mathf.Sin(c) * amp;
                b = Mathf.Sin(c + Mathf.PI) * amp;
                ff = Mathf.Sin(c + Mathf.PI) * amp;
                bf = Mathf.Sin(c) * amp;
            }
            else if (_state == CatState.Jump)
            {
                f = -58f; b = 46f; ff = -46f; bf = 38f;
            }
            else if (_state == CatState.Fall)
            {
                f = 22f; b = -20f; ff = 16f; bf = -14f;
            }
            else
            {
                float idle = Mathf.Sin(_animT * 2.4f) * 2f;
                f = idle; b = -idle; ff = idle; bf = -idle;
            }
            float dt = Time.deltaTime;
            SetZ(_legFront, f, dt, 18f);
            SetZ(_legBack, b, dt, 18f);
            SetZ(_legFrontFar, ff, dt, 18f);
            SetZ(_legBackFar, bf, dt, 18f);
        }

        void UpdateHeadEars(float dt)
        {
            // 頭の上下・向き
            float headZ = _state == CatState.Run ? Mathf.Sin(_animT * (10f + _speed01 * 10f) * 2f) * 3f
                        : _state == CatState.Jump ? 8f
                        : _state == CatState.Fall ? -6f
                        : Mathf.Sin(_animT * 2.2f) * 2f;
            SetZ(_head, headZ, dt, 12f);

            float earBack = (_state == CatState.Jump || _state == CatState.Fall) ? 22f : 0f;
            float twitch = Mathf.Sin(_animT * 3.1f) > 0.96f ? 10f : 0f;
            SetZ(_earL, 14f - earBack - twitch, dt, 14f);
            SetZ(_earR, -12f + earBack + twitch, dt, 14f);

            // 瞬き
            _blinkTimer -= dt;
            if (_blinkTimer <= 0f) { _blink = 1f; _blinkTimer = Random.Range(1.8f, 4.5f); }
            _blink = Mathf.MoveTowards(_blink, 0f, dt * 8f);
            float ey = Mathf.Lerp(1f, 0.12f, _blink);
            _eye.localScale = new Vector3(1f, ey, 1f);
        }

        static void SetZ(Transform t, float targetDeg, float dt, float speed)
        {
            float cur = t.localEulerAngles.z;
            float next = Mathf.LerpAngle(cur, targetDeg, 1f - Mathf.Exp(-speed * dt));
            t.localRotation = Quaternion.Euler(0f, 0f, next);
        }
    }
}

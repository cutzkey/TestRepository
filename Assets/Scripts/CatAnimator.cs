using UnityEngine;

namespace JumpItemGame
{
    public enum CatState { Idle, Run, Jump, Fall }

    /// <summary>
    /// 黒猫プレイヤーの手続きアニメーション。ドット絵パーツを組み上げ、
    /// 脚の運び・尻尾のうねり・耳・瞬き・スクワッシュ&ストレッチを毎フレーム計算する。
    /// 尻尾はパラメトリック曲線で 4 節を配置、耳は頭頂の三角形。
    /// </summary>
    public class CatAnimator : MonoBehaviour
    {
        // 黒猫パレット（真っ黒だと潰れるので少し持ち上げ、リムで縁取り）
        static readonly Color Fur     = new Color32(0x28, 0x28, 0x30, 0xFF);
        static readonly Color FurRim  = new Color32(0x50, 0x50, 0x5E, 0xFF);
        static readonly Color FurDeep = new Color32(0x17, 0x17, 0x1C, 0xFF);
        static readonly Color Grey    = new Color32(0x55, 0x55, 0x60, 0xFF); // 腹・口まわり・肉球
        static readonly Color Pink    = new Color32(0xCE, 0x76, 0x8C, 0xFF);
        static readonly Color EyeCol  = new Color32(0xF0, 0xE7, 0x55, 0xFF); // 黄色い目
        static readonly Color Pupil   = new Color32(0x1A, 0x1A, 0x20, 0xFF);

        Transform _spinNode;   // 空中ジャンプの回転
        Transform _pivot;      // スクワッシュ&ストレッチ
        Transform _head, _eye, _pupil, _earL, _earR;
        Transform _legFrontFar, _legBackFar, _legFront, _legBack;
        readonly Transform[] _tail = new Transform[4];
        readonly float[] _tailLen = { 0.26f, 0.24f, 0.21f, 0.17f };
        Vector2 _tailBase = new Vector2(-0.46f, 0.08f);

        Vector2 _squash = Vector2.one;
        float _animT, _land, _spin;
        float _blinkTimer = 2f, _blink;

        CatState _state = CatState.Idle;
        int _facing = 1;
        float _speed01, _vy;

        void Awake() => BuildRig();

        // ---------------- 構築 ----------------

        static Transform Seg(Transform parent, string name, float len, float thick, Color c, int order)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(parent, false);
            int pw = Mathf.Max(2, Mathf.RoundToInt(thick * 64));
            int ph = Mathf.Max(2, Mathf.RoundToInt(len * 64));
            var sp = PixelArt.RoundRect(pw, ph, pw / 2, (Color32)c, 64);
            PixelArt.Part(pivot, name + "_s", sp, c, order, new Vector3(0f, -len / 2f, 0f));
            return pivot;
        }

        Transform Blob(Transform parent, string name, float w, float h, Color c, int order, Vector2 pos, bool ellipse = true)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            t.localPosition = pos;
            int pw = Mathf.Max(2, Mathf.RoundToInt(w * 64));
            int ph = Mathf.Max(2, Mathf.RoundToInt(h * 64));
            var sprite = ellipse ? PixelArt.Ellipse(pw, ph, (Color32)c, 64)
                                 : PixelArt.RoundRect(pw, ph, Mathf.RoundToInt(Mathf.Min(w, h) * 18), (Color32)c, 64);
            PixelArt.AttachSprite(t.gameObject, sprite, c, order);
            return t;
        }

        Transform Ear(Transform head, string name, Vector2 basePos, float restTilt, int order)
        {
            var pivot = new GameObject(name).transform;
            pivot.SetParent(head, false);
            pivot.localPosition = basePos;
            pivot.localRotation = Quaternion.Euler(0, 0, restTilt);

            var outer = new GameObject(name + "_o");
            outer.transform.SetParent(pivot, false);
            outer.transform.localPosition = new Vector3(0f, 0.18f, 0f);
            outer.transform.localScale = new Vector3(0.42f, 0.6f, 1f);
            PixelArt.AttachSprite(outer, PixelArt.Tri(28, (Color32)Fur, 64), Fur, order);

            var inner = new GameObject(name + "_i");
            inner.transform.SetParent(pivot, false);
            inner.transform.localPosition = new Vector3(0f, 0.16f, 0f);
            inner.transform.localScale = new Vector3(0.22f, 0.38f, 1f);
            PixelArt.AttachSprite(inner, PixelArt.Tri(20, (Color32)Pink, 64), Pink, order + 1);

            return pivot;
        }

        void BuildRig()
        {
            _spinNode = new GameObject("Spin").transform;
            _spinNode.SetParent(transform, false);
            _pivot = new GameObject("Pivot").transform;
            _pivot.SetParent(_spinNode, false);

            // 奥の脚
            _legBackFar  = Seg(_pivot, "LegBackFar", 0.34f, 0.16f, FurDeep, 4);
            _legFrontFar = Seg(_pivot, "LegFrontFar", 0.34f, 0.16f, FurDeep, 4);
            _legBackFar.localPosition = new Vector2(-0.28f, -0.14f);
            _legFrontFar.localPosition = new Vector2(0.22f, -0.14f);

            // 尻尾（フラットな 4 節。位置と角度は毎フレーム計算）
            for (int i = 0; i < 4; i++)
            {
                Color tc = i == 3 ? Grey : Fur;
                _tail[i] = Seg(_pivot, "Tail" + i, _tailLen[i], 0.17f - i * 0.02f, tc, 6);
            }

            // 胴
            var body = Blob(_pivot, "Body", 0.98f, 0.62f, Fur, 10, Vector2.zero, ellipse: false);
            Blob(body, "BodyRim", 1.12f, 0.74f, FurRim, 9, Vector2.zero, ellipse: false);
            Blob(body, "Haunch", 0.64f, 0.64f, Fur, 11, new Vector2(-0.34f, 0f));
            Blob(body, "Belly", 0.66f, 0.32f, Grey, 12, new Vector2(0.08f, -0.17f));
            Blob(body, "Stripe1", 0.34f, 0.10f, FurDeep, 12, new Vector2(-0.02f, 0.18f), ellipse: false);

            // 手前の脚（先に肉球）
            _legBack = Seg(_pivot, "LegBack", 0.36f, 0.18f, Fur, 13);
            _legFront = Seg(_pivot, "LegFront", 0.36f, 0.18f, Fur, 13);
            _legBack.localPosition = new Vector2(-0.22f, -0.14f);
            _legFront.localPosition = new Vector2(0.30f, -0.14f);
            Blob(_legBack, "PawB", 0.2f, 0.12f, Grey, 13, new Vector2(0f, -0.34f));
            Blob(_legFront, "PawF", 0.2f, 0.12f, Grey, 13, new Vector2(0f, -0.34f));

            // 頭
            _head = Blob(_pivot, "Head", 0.54f, 0.5f, Fur, 14, new Vector2(0.5f, 0.28f), ellipse: false);
            Blob(_head, "HeadRim", 0.66f, 0.62f, FurRim, 13, Vector2.zero, ellipse: false);
            _earL = Ear(_head, "EarFar", new Vector2(-0.12f, 0.16f), -20f, 12);   // 奥耳（頭より後ろ）
            _earR = Ear(_head, "EarNear", new Vector2(0.13f, 0.18f), 16f, 15);    // 手前耳
            Blob(_head, "Muzzle", 0.32f, 0.22f, Grey, 16, new Vector2(0.16f, -0.12f));
            Blob(_head, "Nose", 0.08f, 0.06f, Pink, 17, new Vector2(0.25f, -0.09f), ellipse: false);
            _eye = Blob(_head, "Eye", 0.17f, 0.18f, EyeCol, 17, new Vector2(0.11f, 0.04f));
            _pupil = Blob(_eye, "Pupil", 0.055f, 0.15f, Pupil, 18, new Vector2(0.02f, 0f));
            Blob(_head, "Whisker", 0.34f, 0.02f, Grey, 16, new Vector2(0.24f, -0.13f), ellipse: false);
        }

        // ---------------- 駆動 ----------------

        public void SetFacing(int facing) { if (facing != 0) _facing = facing; }

        public void Tick(CatState state, float speed01, float vy)
        {
            _state = state;
            _speed01 = Mathf.Clamp01(speed01);
            _vy = vy;
        }

        public void Land(float impact01) => _land = Mathf.Clamp01(impact01);

        public void AirJump() { _spin = 360f * _facing; _land = 0f; }

        void Update()
        {
            float dt = Time.deltaTime;
            _animT += dt;
            transform.localScale = new Vector3(_facing, 1f, 1f);

            _land = Mathf.MoveTowards(_land, 0f, dt * 3.5f);
            _spin = Mathf.MoveTowards(_spin, 0f, dt * 900f);
            _spinNode.localRotation = Quaternion.Euler(0, 0, _spin);

            UpdateSquash(dt);
            UpdateTail();
            UpdateLegs(dt);
            UpdateHeadEars(dt);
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

        void UpdateTail()
        {
            float a0, da, speed, amp;
            switch (_state)
            {
                case CatState.Run:  a0 = 150f; da = -22f; speed = 13f; amp = 7f; break;
                case CatState.Jump: a0 = 120f; da = -18f; speed = 7f;  amp = 6f; break;
                case CatState.Fall: a0 = 188f; da = -14f; speed = 8f;  amp = 11f; break;
                default:            a0 = 160f; da = -30f; speed = 2.6f; amp = 10f; break;
            }

            Vector2 p = _tailBase;
            for (int i = 0; i < 4; i++)
            {
                float wave = Mathf.Sin(_animT * speed - i * 0.7f) * amp * (0.4f + i * 0.28f);
                float ang = a0 + da * i + wave;
                float rad = ang * Mathf.Deg2Rad;
                Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                Vector2 next = p + dir * _tailLen[i];
                _tail[i].localPosition = (p + next) * 0.5f;
                _tail[i].localRotation = Quaternion.Euler(0, 0, ang + 90f);
                p = next;
            }
        }

        void UpdateLegs(float dt)
        {
            float f, b, ff, bf;
            if (_state == CatState.Run)
            {
                float c = _animT * (10f + _speed01 * 10f);
                float amp = 34f + _speed01 * 16f;
                f = Mathf.Sin(c) * amp;
                b = Mathf.Sin(c + Mathf.PI) * amp;
                ff = Mathf.Sin(c + Mathf.PI) * amp;
                bf = Mathf.Sin(c) * amp;
            }
            else if (_state == CatState.Jump) { f = -58f; b = 46f; ff = -46f; bf = 38f; }
            else if (_state == CatState.Fall) { f = 24f; b = -20f; ff = 16f; bf = -14f; }
            else
            {
                float idle = Mathf.Sin(_animT * 2.4f) * 2f;
                f = idle; b = -idle; ff = idle; bf = -idle;
            }
            SetZ(_legFront, f, dt, 18f);
            SetZ(_legBack, b, dt, 18f);
            SetZ(_legFrontFar, ff, dt, 18f);
            SetZ(_legBackFar, bf, dt, 18f);
        }

        void UpdateHeadEars(float dt)
        {
            float headZ = _state == CatState.Run ? Mathf.Sin(_animT * (10f + _speed01 * 10f) * 2f) * 3f
                        : _state == CatState.Jump ? 7f
                        : _state == CatState.Fall ? -6f
                        : Mathf.Sin(_animT * 2.2f) * 2f;
            SetZ(_head, headZ, dt, 12f);

            bool flat = _state == CatState.Jump || _state == CatState.Fall;
            float twitch = Mathf.Sin(_animT * 3.1f) > 0.95f ? 12f : 0f;
            SetZ(_earL, (-20f) + (flat ? -34f : 0f) - twitch, dt, 14f);
            SetZ(_earR, (16f) + (flat ? 30f : 0f) + twitch, dt, 14f);

            _blinkTimer -= dt;
            if (_blinkTimer <= 0f) { _blink = 1f; _blinkTimer = Random.Range(1.8f, 4.5f); }
            _blink = Mathf.MoveTowards(_blink, 0f, dt * 8f);
            _eye.localScale = new Vector3(1f, Mathf.Lerp(1f, 0.12f, _blink), 1f);

            // 目線を進行方向へ（見た目のわずかな生き感）
            if (_pupil != null)
            {
                float look = _state == CatState.Fall ? -0.06f : 0.05f;
                _pupil.localPosition = Vector3.Lerp(_pupil.localPosition, new Vector3(look, 0f, 0f), 1f - Mathf.Exp(-8f * dt));
            }
        }

        static void SetZ(Transform t, float targetDeg, float dt, float speed)
        {
            float cur = t.localEulerAngles.z;
            float next = Mathf.LerpAngle(cur, targetDeg, 1f - Mathf.Exp(-speed * dt));
            t.localRotation = Quaternion.Euler(0f, 0f, next);
        }
    }
}

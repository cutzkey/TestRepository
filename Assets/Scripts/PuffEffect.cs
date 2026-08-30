using UnityEngine;

namespace JumpItemGame
{
    /// <summary>着地・空中ジャンプ時の砂ぼこり。小さな四角が広がって消える。</summary>
    public class PuffEffect : MonoBehaviour
    {
        struct P { public Transform t; public Vector2 vel; public float life, maxLife, size; }

        P[] _ps;
        float _gravity;

        public static void Spawn(Vector3 pos, int count, Color color, float spread, float gravity)
        {
            var go = new GameObject("Puff");
            go.transform.position = pos;
            var fx = go.AddComponent<PuffEffect>();
            fx.Init(count, color, spread, gravity);
        }

        void Init(int count, Color color, float spread, float gravity)
        {
            _gravity = gravity;
            _ps = new P[count];
            var sprite = PixelArt.RoundRect(6, 6, 1, (Color32)Color.white, 6);
            for (int i = 0; i < count; i++)
            {
                var t = new GameObject("p").transform;
                t.SetParent(transform, false);
                float ang = Random.Range(0f, Mathf.PI);
                float spd = Random.Range(1.2f, 3.4f) * spread;
                var sr = PixelArt.AttachSprite(t.gameObject, sprite, color, 15);
                sr.color = color;
                float sz = Random.Range(0.10f, 0.22f);
                t.localScale = Vector3.one * sz;
                _ps[i] = new P
                {
                    t = t,
                    vel = new Vector2(Mathf.Cos(ang) * spd * (Random.value < 0.5f ? -1f : 1f), Mathf.Sin(ang) * spd),
                    life = 0f,
                    maxLife = Random.Range(0.25f, 0.5f),
                    size = sz
                };
            }
        }

        void Update()
        {
            float dt = Time.deltaTime;
            bool alive = false;
            for (int i = 0; i < _ps.Length; i++)
            {
                ref P p = ref _ps[i];
                if (p.t == null) continue;
                p.life += dt;
                if (p.life >= p.maxLife) { Destroy(p.t.gameObject); p.t = null; continue; }
                alive = true;
                p.vel.y -= _gravity * dt;
                p.vel.x = Mathf.MoveTowards(p.vel.x, 0f, 4f * dt);
                p.t.localPosition += (Vector3)(p.vel * dt);
                float k = 1f - p.life / p.maxLife;
                p.t.localScale = Vector3.one * (p.size * k);
                var sr = p.t.GetComponent<SpriteRenderer>();
                var c = sr.color; c.a = k; sr.color = c;
            }
            if (!alive) Destroy(gameObject);
        }
    }
}

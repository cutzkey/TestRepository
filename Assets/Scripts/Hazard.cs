using UnityEngine;

namespace JumpItemGame
{
    /// <summary>触れるとチェックポイントへ戻される棘など。</summary>
    [RequireComponent(typeof(Collider2D))]
    public class Hazard : MonoBehaviour
    {
        void Reset()
        {
            GetComponent<Collider2D>().isTrigger = true;
        }

        void OnTriggerEnter2D(Collider2D other) => TryKill(other);
        void OnTriggerStay2D(Collider2D other) => TryKill(other);

        static void TryKill(Collider2D other)
        {
            var player = other.GetComponentInParent<PlayerController2D>();
            if (player != null && GameManager.Instance != null)
                GameManager.Instance.KillPlayer();
        }
    }
}

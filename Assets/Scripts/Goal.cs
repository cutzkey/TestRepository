using UnityEngine;

namespace JumpItemGame
{
    /// <summary>触れるとステージクリア。</summary>
    [RequireComponent(typeof(Collider2D))]
    public class Goal : MonoBehaviour
    {
        void Awake() => GetComponent<Collider2D>().isTrigger = true;

        void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponentInParent<PlayerController2D>();
            if (player != null && GameManager.Instance != null)
                GameManager.Instance.Win();
        }
    }
}

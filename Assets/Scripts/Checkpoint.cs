using UnityEngine;

namespace JumpItemGame
{
    /// <summary>通過するとリスポーン地点を更新する。</summary>
    [RequireComponent(typeof(Collider2D))]
    public class Checkpoint : MonoBehaviour
    {
        public Vector2 respawnOffset = new Vector2(0f, 1.1f);

        SpriteRenderer _sprite;
        bool _activated;

        void Awake()
        {
            _sprite = GetComponentInChildren<SpriteRenderer>();
            GetComponent<Collider2D>().isTrigger = true;
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (_activated) return;
            var player = other.GetComponentInParent<PlayerController2D>();
            if (player == null || GameManager.Instance == null) return;

            _activated = true;
            GameManager.Instance.SetCheckpoint((Vector2)transform.position + respawnOffset);
            if (_sprite != null) _sprite.color = new Color(0.3f, 1f, 0.4f);
        }
    }
}

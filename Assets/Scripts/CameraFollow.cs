using UnityEngine;

namespace JumpItemGame
{
    /// <summary>プレイヤーを滑らかに追従。進行方向を少し先読みする。</summary>
    public class CameraFollow : MonoBehaviour
    {
        public Transform target;
        public float smoothTime = 0.18f;
        public float yOffset = 1.5f;
        public float minY = 2.5f;

        Vector3 _vel;
        Transform _boundTarget;
        Rigidbody2D _targetBody;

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

            transform.position = Vector3.SmoothDamp(transform.position, desired, ref _vel, smoothTime);
        }
    }
}

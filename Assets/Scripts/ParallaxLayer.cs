using UnityEngine;

namespace JumpItemGame
{
    /// <summary>カメラより遅く動く背景レイヤー。factor 0=固定 / 1=カメラ追従。</summary>
    public class ParallaxLayer : MonoBehaviour
    {
        public Transform cam;
        public float factor = 0.3f;
        public float z = 5f;

        void LateUpdate()
        {
            if (cam == null)
            {
                if (Camera.main == null) return;
                cam = Camera.main.transform;
            }
            transform.position = new Vector3(cam.position.x * factor, cam.position.y * factor - 1f, z);
        }
    }
}

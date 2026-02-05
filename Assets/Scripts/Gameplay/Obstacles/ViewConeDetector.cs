using UnityEngine;

namespace Gameplay.Obstacles
{
    public enum ThreatType
    {
        Camera,
        Guard
    }

    /// <summary>
    /// Єдине місце детекції гравця: висить на ViewCone (PolygonCollider2D isTrigger).
    /// - OnTriggerEnter/Exit
    /// - Шле події вгору (OnPlayerDetected/OnPlayerLost)
    /// - Дає одноразовий step-alert при вході
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ViewConeDetector : MonoBehaviour
    {
        [Header("Detection")]
        [SerializeField] private string playerTag = "Player";

        [Header("Threat")]
        [SerializeField] private ThreatType threatType = ThreatType.Camera;

        private Collider2D _col;
        private AlertManager _alert;

        private bool _playerInside;

        private void Awake()
        {
            _col = GetComponent<Collider2D>();
            _col.isTrigger = true;

            _alert = FindFirstObjectByType<AlertManager>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_playerInside) return;
            if (!other.CompareTag(playerTag)) return;

            _playerInside = true;

            // 1) Step-alert (один раз на вхід)
            if (_alert != null)
            {
                switch (threatType)
                {
                    case ThreatType.Camera:
                        _alert.AddCameraAlert();
                        break;
                    case ThreatType.Guard:
                        _alert.AddGuardAlert();
                        break;
                }
            }

            // 2) Повідомити obstacle (батька)
            SendMessageUpwards("OnPlayerDetected", SendMessageOptions.DontRequireReceiver);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!_playerInside) return;
            if (!other.CompareTag(playerTag)) return;

            _playerInside = false;

            SendMessageUpwards("OnPlayerLost", SendMessageOptions.DontRequireReceiver);
        }
    }
}

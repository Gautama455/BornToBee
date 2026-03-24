// ѕередатчик Ч инициирует сигнал
using UnityEngine;

namespace PylonSystem.Anton
{
    public class TransmiterPylon : Pylon, ITransmitterable
    {
        private LineRenderer _lineRenderer;

        private GameObject _localReciever;

        public bool IsRecievered => _localReciever != null;

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
        }

        private void Start()
        {
            _isActive = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            Debug.Log($"{other.gameObject.name} зашел в коллайдер");

            TryConnectTransmite(other);
        }

        private void OnTriggerExit(Collider other)
        {
            Disconnect(other);
        }

        private void FixedUpdate()
        {
            if (_isActive && _localReciever != null)
            {
                DrawRay(transform.position + Vector3.up * 1f, _localReciever.transform.position + Vector3.up * 1f);
            }
            else
            {
                DeleteRay();
            }
        }

        public void Transmite(IRecieverable target)
        {
            if (!_isActive)
            {
                Debug.Log($"[INFO] ѕередатчик {gameObject.name}: сигнал не активен.");
                return;
            }

            if (target != null)
            {
                Debug.Log($"[INFO] ѕередатчик {gameObject.name}: отправка сигнала к {target}");
                target.Recieve(this);
            }
        }

        public void DrawRay(Vector3 origin, Vector3 target)
        {
            _lineRenderer.startWidth = 5f;
            _lineRenderer.endWidth = 5f;
            _lineRenderer.positionCount = 2;
            _lineRenderer.SetPosition(0, origin);
            _lineRenderer.SetPosition(1, target);
        }

        public void DeleteRay()
        {
            _lineRenderer.positionCount = 0;
        }

        private void TryConnectTransmite(Collider other)
        {
            if (_localReciever == null &&
                other.TryGetComponent<IRecieverable>(out var receiver) &&
                this._isActive)
            {

                Debug.Log($"{other.gameObject.name} может получить сигнал");
                _localReciever = other.gameObject;
                Transmite(receiver);
            }
            else
            {
                Debug.Log($"{other.gameObject.name} не может получить сигнал");
            }
        }

        private void Disconnect(Collider other)
        {
            if (other.gameObject == _localReciever)
            {
                _localReciever = null;
                DeleteRay();
            }
        }
    }
}
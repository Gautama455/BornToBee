using UnityEngine;

namespace PylonSystem.Anton
{
    public class RepeaterPylon : Pylon, IRepeatable
    {
        private GameObject _localReciever;
        private GameObject _localTransmitter;

        public bool IsRecievered => _localReciever != null;
        public bool IsTransmittered => _localTransmitter != null;

        private LineRenderer _lineRenderer;

        private void Awake()
        {
            _lineRenderer = GetComponent<LineRenderer>();
        }

        private void Start()
        {
            _isActive = false;
            _localReciever = null;
            _localTransmitter = null;
        }

        // Вход объекта в зону ретранслятора
        private void OnTriggerEnter(Collider other)
        {
            if (_localTransmitter == null &&
                    other.gameObject.TryGetComponent<ITransmitterable>(out var transmiter))
            {
                Debug.Log($"Обнаружен передатчик {other.gameObject.name} с IsActive == false, соединение...");
                _localTransmitter = other.gameObject;
                Recieve(transmiter);
                return;
            }

            // передача сигнал
            if (_localReciever == null &&
                    other.TryGetComponent<IRecieverable>(out var receiver))
            {
                Debug.Log($"{other.gameObject.name} может получить сигнал");
                _localReciever = other.gameObject;
                Transmite(receiver);
                return;
            }
            else
            {
                Debug.Log($"{other.gameObject.name} не может получить сигнал \n" +
                    $"Is active: {this._isActive}\n" +
                    $"Local reciever is null: {_localReciever == null}\n" +
                    $"Local transmiter is null: {_localTransmitter == null}");
                return;
            }
        }

        // Выход объекта из зоны ретранслятора
        private void OnTriggerExit(Collider other)
        {
            if (other.gameObject == _localTransmitter)
            {
                _localTransmitter = null;
                _isActive = false;
                DeleteRay();
            }
            if (other.gameObject == _localReciever)
            {
                _localReciever = null;
            }
        }

        private void FixedUpdate()
        {
            if (_isActive && _localReciever != null)
            {
                DrawRay(transform.position + Vector3.up * 0.2f, _localReciever.transform.position + Vector3.up * 0.2f);
            }
            else
            {
                DeleteRay();
            }
        }

        // Получение сигнала извне (например, от передатчика или другого ретранслятора)
        public void Recieve(ITransmitterable sender)
        {
            //if (!_isActive)
            //{
            //    _isActive = true;
            //    Debug.Log($"[INFO] Ретранслятор {gameObject.name}: активирован сигналом от {sender.GetType().Name}");
            //}
            _isActive = true;
            Debug.Log($"[INFO] Ретранслятор {gameObject.name}: активирован сигналом от {sender.GetType().Name}");

            _localTransmitter = (sender as Component)?.gameObject;
        }

        // Отправка сигнала другому объекту
        public void Transmite(IRecieverable target)
        {
            if (!_isActive)
            {
                Debug.Log($"[INFO] Ретранслятор {gameObject.name}: не активен, не может передавать сигнал.");
                return;
            }

            Debug.Log($"[INFO] Ретранслятор {gameObject.name}: передаёт сигнал...");
            target.Recieve(this);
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
    }
}
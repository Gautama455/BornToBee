using UnityEngine;

namespace PylonSystem.Anton
{
    public class ReceiverPylon : Pylon, IRecieverable
    {
        public void Recieve(ITransmitterable sender)
        {
            if (!_isActive)
            {
                _isActive = true;
                Debug.Log($"[INFO] Приемник {gameObject.name}: активирован и принял сигнал от {sender.GetType().Name} (задача выполнена!)");
            }
            else
            {
                Debug.Log($"[INFO] Приемник {gameObject.name}: сигнал принят от {sender.GetType().Name} (задача выполнена!)");
            }

            // Полезное действие — например, меняем цвет на зелёный
            ActivateEffect();
        }

        private void ActivateEffect()
        {
            // Пример полезного действия: сменить цвет объекта
            var renderer = GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.green;
            }

            // Можно добавить любую полезную логику: запуск анимации, подсчет чего-либо, вызов события и т.п.
            // Например:
            // PlaySignalReceivedAnimation();
            // StartCoroutine(ExtraFeedback());
        }
    }
}
using UnityEngine;

namespace PylonSystem.Anton
{
    // Базовый класс: абстрактный, без прямой реализации интерфейсов
    public abstract class Pylon : MonoBehaviour
    {
        protected bool _isActive;

        public bool IsActive => _isActive;
    }
}

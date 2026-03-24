using Unity.VisualScripting;
using UnityEngine;

namespace PlayerController.Anton
{
    public abstract class RobotBase : MonoBehaviour, IPlayerController
    {
        protected bool _isEnabled = false;

        public virtual void Move() { CheckEnabled(); }
        public virtual void Interact() { CheckEnabled(); }

        public virtual void EnableController() { }

        public virtual void DisableController() { }

        protected void CheckEnabled() { if (!_isEnabled) Debug.Log($"Объект {this.GetType()} не активен"); }

    }
}
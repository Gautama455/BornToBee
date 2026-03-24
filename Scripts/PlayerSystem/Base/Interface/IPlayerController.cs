using UnityEngine;

namespace PlayerController.Anton
{
    public interface IPlayerController
    {
        public void Move();
        public void Interact();

        public void EnableController();

        public void DisableController();
    }
}
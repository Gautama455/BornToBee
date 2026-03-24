using UnityEngine;

namespace PlayerController.Anton
{
    public class BigRobot : RobotBase
    {
        [Header("Ссылка на камеру")]
        [SerializeField] private GameObject _camera;

        [Range(1f, 200f)]
        [SerializeField] private float _sensitivity = 100f;

        private float _rotationX;
        private float _rotationY;

        public override void EnableController()
        {
            if (_camera != null)
                _camera.SetActive(true);
            _camera.transform.rotation = Quaternion.Euler(90, 90, 90);

        }

        public override void DisableController()
        {
            if (_camera != null)
                _camera.SetActive(false);
        }

        public override void Interact()
        {
            base.Interact();
        }

        public override void Move()
        {
            ApplyRotate();
        }

        private void ApplyRotate() // применить поворот
        {
            float mouseX = Input.GetAxis("Mouse X") * _sensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * _sensitivity * Time.deltaTime;

            _rotationX -= mouseY;
            _rotationX = Mathf.Clamp(_rotationX, -90f, 90f); // ограничиваем наклон по вертикали

            _rotationY += mouseX;

            _camera.transform.rotation = Quaternion.Euler(_rotationX, _rotationY, 0f);

        }
    }
}
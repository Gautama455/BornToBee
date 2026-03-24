using UnityEngine;
using DefaultCursor = UnityEngine.Cursor;

namespace PlayerController.Anton
{
    [RequireComponent(typeof(CharacterController))]
    public class SpiderRobot : RobotBase
    {
        [Header("Основные характеристики")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _gravity = -9.8f;

        [Range(1f, 200f)]
        [SerializeField] private float _sensitivity = 150f;

        [Header("Камера")]
        [SerializeField] private GameObject _firstPersonCamera;
        [SerializeField] private Canvas _cameraCanvas;

        [Header("Ссылка на ChapterController")]
        [SerializeField] private CharacterController _characterController;

        [Header("Ссылка на слои по которым можно ходить")]
        [SerializeField] private LayerMask _floorLayerMask;
        [SerializeField] private LayerMask _defaultLayerMask;
        [SerializeField] private Transform _checkGroundPoint;
        private float _checkGroundSphereRadius = 0.2f;

        private float _rotationX;
        private bool _isGrounded;

        private Vector3 _velosity;
        private Vector3 _movementVector;

        public override void EnableController()
        {
            // активируем chapterController
            _characterController = GetComponent<CharacterController>();
            _characterController.enabled = true;

            if (_firstPersonCamera != null)
                _firstPersonCamera.SetActive(true);
            _cameraCanvas.enabled = true;
            SetCanvasSizeToFullScreen();

            // фиксируем курсор в центре экрана и делаем его невидимым
            DefaultCursor.lockState = CursorLockMode.Locked;
            DefaultCursor.visible = false;
        }

        public override void DisableController()
        {
            _characterController.enabled = false;
            _cameraCanvas.enabled = false;
            _firstPersonCamera.SetActive(false);
            DefaultCursor.lockState = CursorLockMode.None;
        }

        public override void Move()
        {
            ApplyMove();
            ApplyRotate();
            ApplyGravity();
        }

        public override void Interact()
        {
            base.Interact();
            // далее реализуем логику взаимодействия
        }

        private void ApplyMove() //применить движение
        {
            float moveX = Input.GetAxis("Horizontal");
            float moveY = Input.GetAxis("Vertical");

            _movementVector = transform.forward * moveY + transform.right * moveX;

            if (moveX != 0 || moveY != 0)
                _characterController.Move(_movementVector * _moveSpeed * Time.deltaTime);
        }

        private void ApplyRotate() // применить поворот
        {
            float mouseX = Input.GetAxis("Mouse X") * _sensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * _sensitivity * Time.deltaTime;

            _rotationX -= mouseY;
            _rotationX = Mathf.Clamp(_rotationX, -30f, 30f);

            _firstPersonCamera.transform.localRotation = Quaternion.Euler(_rotationX, 0, 0);
            transform.Rotate(Vector3.up * mouseX);
        }

        private void ApplyGravity() // применить гравитацию
        {
            _isGrounded = Physics.CheckSphere(_checkGroundPoint.position, _checkGroundSphereRadius, _floorLayerMask) ||
                Physics.CheckSphere(_checkGroundPoint.position, _checkGroundSphereRadius, _defaultLayerMask);

            if (_isGrounded && _velosity.y < 0)
            {
                _velosity.y = 0;
            }

            _velosity.y = Time.deltaTime * _gravity;

            _characterController.Move(_velosity);
        }

        private void SetCanvasSizeToFullScreen() //установить размеры Canvas по размеру экрана
        {
            RectTransform rectTransform = _cameraCanvas.GetComponent<RectTransform>();
            Camera camera = _firstPersonCamera.GetComponent<Camera>();

            float distance = Vector3.Distance(_firstPersonCamera.transform.position, _cameraCanvas.transform.position);

            rectTransform.sizeDelta = new Vector2(Screen.width, Screen.height);
            rectTransform.transform.position = camera.transform.position + camera.transform.forward * distance;
            rectTransform.rotation = camera.transform.rotation;
        }
    }
}
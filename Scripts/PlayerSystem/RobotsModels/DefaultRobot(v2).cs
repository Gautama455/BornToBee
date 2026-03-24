using UnityEngine;
using SystemCursor = UnityEngine.Cursor;
using PlayerController.Misha;
using PlayerInstance = PlayerController.Misha.PlayerInstance;

namespace PlayerController.Anton
{
    [RequireComponent(typeof(Animator))]
    public class DefaultRobot : RobotBase
    {
        [Header("Основные характеристики")]
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _gravity = -9.8f;
        [SerializeField] private float stepLength = 0.4f;

        [Range(1f, 200f)]
        [SerializeField] private float _sensitivity = 150f;

        [Header("Ссылка на ChapterController")]
        [SerializeField] private CharacterController _characterController;

        [Header("Настойки камеры")]
        [SerializeField] private GameObject _thirdPersonCamera;
        [SerializeField] private float _cameraDistance = 2f;
        [SerializeField] private float _cameraHeight = 1f;

        [Header("Анимации")]
        [SerializeField] private AnimationsManager _animationsManager;
        // текущая анимация
        private GameObject _currentAnimModel;

        [Header("Найстойки гравитации")]
        [SerializeField] private Transform _checkGroundPoint;
        [SerializeField] private LayerMask _floorLayerMask;
        [SerializeField] private LayerMask _defaultLayerMask;
        private float _checkGroundSphereRadius = 0.2f;
        private bool _isGrounded;

        // векторы гравитации и направления движения
        private Vector3 _velocity;
        private Vector3 _movementVector;

        private Camera _camera;
        private Vector3 _cameraPivot;
        private float _yaw; // угол поворота камеры вокруг вертикальной по оси Y
        private float _pitch; // угол наклона камеры вверх и вниз по оси X

        /// <summary>
        /// поля для корректного движения камеры
        /// </summary>
        private float _minCameraDistance = 1f; // Минимальное расстояние камеры до игрока
        private float _currentCameraDistance;
        private Renderer _playerRenderer; // Renderer модели игрока
        private float _transparentAlpha = 0.3f;
        private float _opaqueAlpha = 1f;

        public float GetСameraDistance()
        {
            return _cameraDistance;
        }

        public override void EnableController()
        {
            _characterController = GetComponent<CharacterController>();

            SystemCursor.lockState = CursorLockMode.Locked;
            SystemCursor.visible = false;

            if (_characterController != null)
                _characterController.enabled = true;

            if (_thirdPersonCamera != null)
                _thirdPersonCamera.SetActive(true);

            _camera = _thirdPersonCamera.GetComponent<Camera>();

            InitializeCamera();
            _playerRenderer = _currentAnimModel?.GetComponent<Renderer>();
        }

        public override void DisableController()
        {
            PlayerInstance.playerInstance.AnimationsManager.currentAnimation = "Idle";
            PlayerInstance.playerInstance.AnimationsManager.PlayAnimation("Idle");

            if (_characterController != null)
                _characterController.enabled = false;

            if (_thirdPersonCamera != null)
                _thirdPersonCamera.SetActive(false);
        }

        public override void Move()
        {
            if (PlayerInstance.playerInstance._canMoving)
            {
                ApplyRotate();

                if (!PlayerInstance.playerInstance.InteractionManager.isSitting && _characterController.enabled)
                {
                    ApplyMove();
                    ApplyGravity();
                }
            }
        }

        public override void Interact()
        {
            base.Interact();
        }
        private void ApplyMove()
        {
            float moveY = Input.GetAxis("Horizontal");
            float moveX = Input.GetAxis("Vertical");

            Vector3 rightVector = _camera.transform.right;
            rightVector.y = 0;
            rightVector.Normalize();

            Vector3 forwardVector = _camera.transform.forward;
            forwardVector.y = 0;
            forwardVector.Normalize();

            _movementVector = forwardVector * moveX + moveY * rightVector;

            if (_movementVector.magnitude > float.Epsilon)
            {
                if (PlayerInstance.playerInstance.InteractionManager.CheckTaked() == null)
                {
                    if (_animationsManager.currentAnimation != "Walk" && !_animationsManager.idleWalkBlock)
                    {
                        _animationsManager.PlayAnimation("Walk");
                        _animationsManager.currentAnimation = "Walk";
                    }
                }
                else
                {
                    if (_animationsManager.currentAnimation != "WalkWithItem")
                    {
                        _animationsManager.PlayAnimation("WalkWithItem");
                        _animationsManager.currentAnimation = "WalkWithItem";
                    }
                }

                transform.rotation = Quaternion.LookRotation(_movementVector.normalized);
                _characterController?.Move(_movementVector.normalized * _moveSpeed * Time.deltaTime);

                //if (PlayerInstance.playerInstance.SoundManager.walkPlaySoundCoroutine == null && _characterController.isGrounded)
                    //PlayerInstance.playerInstance.SoundManager.walkPlaySoundCoroutine = StartCoroutine(PlayerInstance.playerInstance.SoundManager.walkPlaySound(stepLength));
            }
            else
            {
                if (PlayerInstance.playerInstance.InteractionManager.CheckTaked() == null)
                {
                    if (_animationsManager.currentAnimation != "Idle" && !_animationsManager.idleWalkBlock)
                    {
                        _animationsManager.PlayAnimation("Idle");
                        _animationsManager.currentAnimation = "Idle";
                    }
                }
                else
                {
                    if (_animationsManager.currentAnimation != "IdleWithItem")
                    {
                        _animationsManager.PlayAnimation("IdleWithItem");
                        _animationsManager.currentAnimation = "IdleWithItem";
                    }
                }
            }
        }


        /// <summary>
        /// чтобы применить скопируй на своего defaultRobot метод ApplyRotate
        /// </summary>
        private void ApplyRotate()
        {
            float mouseX = Input.GetAxis("Mouse X") * _sensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * _sensitivity * Time.deltaTime;

            _yaw += mouseX;
            _pitch -= mouseY;
            _pitch = Mathf.Clamp(_pitch, -60, 60);

            // Применяем поворот камеры
            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            _camera.transform.rotation = rotation;

            _cameraPivot = transform.position + Vector3.up * _cameraHeight;

            // Рассчитываем желаемую позицию камеры
            Vector3 desiredCameraPos = _cameraPivot - _camera.transform.forward * _cameraDistance;

            // Проверяем препятствия между pivot и желаемой позицией камеры
            if (Physics.Linecast(_cameraPivot, desiredCameraPos, out RaycastHit hit))
            {
                // Сглаживаем текущее расстояние до точки столкновения
                _currentCameraDistance = Mathf.Lerp(_currentCameraDistance, hit.distance, Time.deltaTime * 10f);
            }
            else
            {
                _currentCameraDistance = Mathf.Lerp(_currentCameraDistance, _cameraDistance, Time.deltaTime * 10f);
            }

            // Устанавливаем позицию камеры с учётом текущей дистанции
            Vector3 cameraOffset = _camera.transform.forward * -_currentCameraDistance;
            _thirdPersonCamera.transform.position = _cameraPivot + cameraOffset;
            _thirdPersonCamera.transform.LookAt(_cameraPivot);

            // Переключаем прозрачность модели игрока в зависимости от расстояния
            if (_playerRenderer != null)
            {
                Color color = _playerRenderer.material.color;
                float targetAlpha = _currentCameraDistance < _minCameraDistance ? _transparentAlpha : _opaqueAlpha;
                color.a = Mathf.Lerp(color.a, targetAlpha, Time.deltaTime * 10f);
                _playerRenderer.material.color = color;
            }
        }

        public float GetCameraHeight()
        {
            return _cameraHeight;
        }

        public void SetSmoothedPivotPoint(Vector3 pivot)
        {
            _cameraPivot = pivot;
        }

        private void ApplyGravity()
        {
            _isGrounded = Physics.CheckSphere(_checkGroundPoint.position, _checkGroundSphereRadius, _floorLayerMask) ||
                Physics.CheckSphere(_checkGroundPoint.position, _checkGroundSphereRadius, _defaultLayerMask);

            if (_isGrounded && _velocity.y < 0)
            {
                _velocity.y = 0;
            }

            _velocity.y = Time.deltaTime * _gravity;

            _characterController?.Move(_velocity);
        }

        public void ChangeAnimModel(GameObject model)
        {
            if (_currentAnimModel == model) return;

            _currentAnimModel = model;
        }

        public void InitializeCamera()
        {
            Vector3 pivot = transform.position + Vector3.up * _cameraHeight;
            Vector3 desiredPosition = pivot - transform.forward * _cameraDistance;
            _thirdPersonCamera.transform.position = desiredPosition;
            _thirdPersonCamera.transform.LookAt(pivot);

            // Синхронизация угла _yaw с направлением персонажа
            _yaw = transform.eulerAngles.y;
            _pitch = 0f;
        }
    }
}
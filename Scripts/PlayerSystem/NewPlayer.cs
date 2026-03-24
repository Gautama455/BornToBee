using UnityEngine;
using PlayerController.Misha;
using SpiderSpawner = PlayerController.Misha.SpiderSpawner;

namespace PlayerController.Anton
{
    public class NewPlayer : MonoBehaviour
    {
        [Header("Ссылки на контроллеры")]
        [SerializeField] private GameObject _defaultRobot;

        [SerializeField] private float _moveInDistance = 10;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private InteractionManager _interactionManager;
        [SerializeField] private AnimationsManager _animationsManager;
        [SerializeField] private SoundManager _soundManager;

        [SerializeField] private GameObject _useTipPrefab;
        [SerializeField] private GameObject _moveInTipPrefab;
        [SerializeField] private GameObject _guidePanel;
        [SerializeField] private Vector2 _pivotOffset = new Vector2(150, 200);

        public AudioSource AudioSource => _audioSource;
        public InteractionManager InteractionManager => _interactionManager;
        public AnimationsManager AnimationsManager => _animationsManager;
        public SoundManager SoundManager => _soundManager;

        public IPlayerController CurrentController => _currentController;
        public GameObject CurrentCharacter => _currentCharacter;
        public bool _canMoving = true;

        private IPlayerController _currentController;
        private GameObject _currentCharacter;
        private Ray _ray;
        private GameObject _tipObject;
        private GameObject _useTip;
        private GameObject _moveInTip;

        public float GetMoveInDistance()
        {
            return _moveInDistance;
        }

        private void Awake()
        {
            ActivateRobot(_defaultRobot);
            PlayerInstance.SetPlayerInstance(this);
            _interactionManager = _currentCharacter.GetComponent<InteractionManager>();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                Vector3 cameraPosition = Camera.main.transform.position + (Camera.main.transform.forward * _defaultRobot.GetComponent<DefaultRobot>().GetСameraDistance());
                Vector3 cameraForward = Camera.main.transform.forward;
                _ray = new Ray(cameraPosition, cameraForward);
                if (Physics.Raycast(_ray, out RaycastHit hitInfo, _moveInDistance) &&
                    hitInfo.collider.GetComponent<SpiderSpawner>() is SpiderSpawner spawner)
                    spawner.TrySpawn();

                if (_currentController is DefaultRobot)
                {
                    Debug.DrawRay(_ray.origin, _ray.direction * _moveInDistance, Color.red, 1f);
                    TrySwitchToReycastedRobot(_ray);
                }
                else
                {
                    ActivateRobot(_defaultRobot);
                }
            }

            _guidePanel.transform.position = _guidePanel.transform.parent.transform.position - new Vector3(_pivotOffset.x, _pivotOffset.y, 0);

            //Показ типсов

            GameObject lookObject = _interactionManager.GetLookedAtObject(_moveInDistance);

            if (lookObject != null)
            {
                var interactable = lookObject.GetComponent<IActionEvent>();
                if (interactable is InteractableObject io && lookObject.GetComponent<ActionInteraction>()?.isActive == true)
                {
                    ShowTip(ref _useTip, _useTipPrefab, lookObject);
                }
                else if (lookObject.CompareTag("MoveIn"))
                {
                    ShowTip(ref _moveInTip, _moveInTipPrefab, lookObject);
                }
                else
                {
                    ClearTips();
                }
            }
            else
            {
                ClearTips();
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                _interactionManager?.TryUse();
            }
            else if (Input.GetKeyDown(KeyCode.G))
            {
                if (Guide.guide != null && _canMoving && _currentController is DefaultRobot)
                {
                    if (Guide.guide.isOn) Guide.guide.Hide();
                    else Guide.guide.Show();
                }
            }
        }

        private void FixedUpdate()
        {
            _currentController.Move();
        }

        private void ShowTip(ref GameObject tip, GameObject prefab, GameObject target)
        {
            if (tip != null && _tipObject == target) return;

            ClearTips();

            Canvas canvas = FindFirstObjectByType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("Canvas not found in scene!");
                return;
            }

            _tipObject = target;
            tip = Instantiate(prefab, canvas.transform.position, Quaternion.Euler(0, 0, -30));
            tip.transform.SetParent(canvas.transform);
            canvas.transform.GetChild(canvas.transform.childCount - 1).SetAsFirstSibling();
        }

        private void ClearTips()
        {
            _tipObject = null;
            if (_useTip != null) Destroy(_useTip);
            if (_moveInTip != null) Destroy(_moveInTip);
        }

        private void ActivateRobot(GameObject character)
        {
            if (_currentCharacter != null)
            {
                _currentController.DisableController();
                //_currentCharacter.SetActive(false);
            }

            _currentCharacter = character;
            _currentCharacter.SetActive(true);

            _currentController = _currentCharacter.GetComponent<IPlayerController>();
            if (_currentController == null)
            {
                Debug.LogError("IPlayerController не найден на объекте робота!");
                return;
            }

            _currentController.EnableController();
        }

        public void TrySwitchToReycastedRobot(Ray ray)
        {
            if (Physics.Raycast(ray, out RaycastHit hitInfo, _moveInDistance))
            {
                GameObject hitObject = hitInfo.collider.gameObject;
                if (hitObject == PlayerInstance.playerInstance.CurrentCharacter)
                {
                    Debug.Log("Ray hit current character, skipping");
                    return;
                }
                IPlayerController nextPlayerController = hitObject.GetComponent<IPlayerController>();
                if (nextPlayerController != null)
                {
                    ActivateRobot(hitObject);
                }
                else
                {
                    Debug.Log("Объект не является роботом. Переключение невозможно");
                }
            }
        }

    }
}
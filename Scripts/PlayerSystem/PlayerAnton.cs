using UnityEngine;

namespace PlayerController.Anton.Old
{
    public class PlayerAnton : MonoBehaviour
    {

        [Header("Ссылки на контроллеры")]
        [SerializeField] private GameObject _defaultRobotPrefab;

        private GameObject _currentModel;

        public GameObject CurrentModel => _currentModel;

        //private InteractionManager _interactionManager;

        private IPlayerController _currentController;

        private Ray _ray; // луч дефолтного робота

        private void Awake()
        {
            //_interactionManager = GetComponent<InteractionManager>();
            ActivateRobot(_defaultRobotPrefab);
        }

        private void Update()
        {
            if (_currentController is DefaultRobot)
            {
                _ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
                //Ray ray = new Ray(_currentModel.transform.position + Vector3.up * 1.5f, _currentModel.transform.forward);
                Debug.DrawRay(_ray.origin, _ray.direction * 20, Color.red);
            }            

            if (Input.GetKeyDown(KeyCode.Q))
            {
                if (_currentController is DefaultRobot)
                {
                    TrySwitchToReycastedRobot(_ray);
                }
                else
                {
                    ActivateRobot(_defaultRobotPrefab);
                }
            }

            _currentController.Move();

            if (Input.GetKeyDown(KeyCode.E))
            {
                //_interactionManager.TryUse();
            }
        }

        private void ActivateRobot(GameObject prefab)
        {
            if (_currentModel != null)
            {
                // Вызываем метод отключения управления (отключает камеру и контроллер)
                _currentController.DisableController();

                // Не отключаем сам объект, чтобы остальные компоненты могли работать или оставаться видимыми
                _currentModel.SetActive(true);
            }

            _currentModel = prefab;

            // Включаем новый робот и получаем контроллер
            _currentModel.SetActive(true);

            _currentController = _currentModel.GetComponent<IPlayerController>();
            if (_currentController == null)
            {
                Debug.LogError("IPlayerController не найден на объекте робота!");
                return;
            }

            // Вызываем метод включения управления (включает камеру и контроллер)
            _currentController.EnableController();
        }

        private void TrySwitchToReycastedRobot(Ray ray)
        {
            if (Physics.Raycast(ray, out RaycastHit hitInfo, 5f))
            {
                GameObject hitObject = hitInfo.collider.gameObject;
                IPlayerController nextPlayerController = hitObject.GetComponent<IPlayerController>();
                if (nextPlayerController != null)
                {
                    ActivateRobot(hitObject);
                }
                else
                {
                    Debug.Log("Объект не является роботом. переключение невозможно");
                }
            }
        }
    }
}

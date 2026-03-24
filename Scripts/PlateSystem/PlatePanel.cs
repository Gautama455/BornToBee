using PlayerController.Anton;
using Unity.VisualScripting;
using UnityEngine;

namespace PanelSystem
{
    public class PlatePanel : MonoBehaviour
    {
        [Header("Цвет индикатора")]
        [SerializeField] private ColorData _colorData;

        [Header("Ссылка на GameObject GlowingElemet для замены цвета")]
        [SerializeField] private GameObject _materialGameObject;

        [Header("Ссылка на пилон")]
        [SerializeField] private GameObject _gameObject;

        /// <summary>
        /// В это поле записывается GameObject который по цвету сюда подходит
        /// </summary>
        private GameObject _currentRobot;

        /// <summary>
        /// Проверяет следующие условия:
        ///     - Является ли тот кто встал на панель объектом SpiderRobot
        ///     - Есть ли у него компонент ColorData
        ///     - Совпаает ли цвет панели и цвет робота
        ///     - И проверяет что на этой панели еще не стоит объект SpiderRobot с правильным цветом
        /// Если все условия верны то возвращает true.
        /// </summary>
        /// <param name="player"></param>
        /// <returns></returns>
        private bool CheckEnterRobot(GameObject player) =>player.gameObject.TryGetComponent<SpiderRobot>(out var spiderRobot) &&
                spiderRobot.TryGetComponent<ColorData>(out var spiderColorData) &&
                this._colorData.CorrectColor == spiderColorData.CorrectColor &&
                _currentRobot == null;


        /// <summary>
        ///Проверяет следующие условия:
        ///     - И стоит ли уже на этой панели объект SpiderRobot с правильным цветом
        /// Если все условия верны то возвращает true.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        private bool CheckExitRobot(Collider other) => this._currentRobot == other.gameObject;

        /// <summary>
        /// Если на панель встал встал правильный робот то true
        /// </summary>
        private bool _enabled;
        [HideInInspector] public bool Enabled => _enabled;

        private void Start()
        {
            _enabled = false;
            _currentRobot = null;
        }

        private void OnTriggerEnter(Collider other)
        {
            CheckPlayer(other.gameObject);
        }

        private void OnTriggerExit(Collider other)
        {
            if (CheckExitRobot(other))
            {
                this._enabled = false;
                SetPanelMaterial(PanelColor.Disabled);
            }
        }

        public void CheckPlayer(GameObject player)
        {
            if (CheckEnterRobot(player))
            {
                Debug.Log("Цвет подобран правильно");
                _enabled = true;
                SetPanelMaterial(player.GetComponent<ColorData>().CorrectColor);
            }
            else
            {
                Debug.Log("Цвет подобран неправильно");
                SetPanelMaterial(this._colorData.CorrectColor);
            }
        }

        private void SetPanelMaterial(PanelColor color)
        {
            switch (color)
            {
                case PanelColor.Octarine: _materialGameObject.GetComponent<MeshRenderer>().material = _colorData.OctarineMaterial; break;
                case PanelColor.Blue: _materialGameObject.GetComponent<MeshRenderer>().material = _colorData.BlueMaterial; break;
                case PanelColor.Red: _materialGameObject.GetComponent<MeshRenderer>().material = _colorData.RedMaterial; break;
                case PanelColor.Green: _materialGameObject.GetComponent<MeshRenderer>().material = _colorData.GreenMaterial; break;
                case PanelColor.Yellow: _materialGameObject.GetComponent<MeshRenderer>().material = _colorData.YellowMaterial; break;
                case PanelColor.Disabled: _materialGameObject.GetComponent<MeshRenderer>().material = _colorData.DisabledMaterial; break;
            }
        }
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MainMenu.Settings.Anton
{
    public class SettingsMenu : MonoBehaviour
    {
        [Header("Счетчик FPS")]
        [SerializeField] UnityEngine.UI.Toggle _fpsBox;
        [SerializeField] TextMeshProUGUI _fpsText;

        [Header("Кнопка возврата в меню")]
        [SerializeField] Button _backMenuButton;

        [Header("Настройки звука")]
        [SerializeField] private Slider _volumeSlider;
        [SerializeField] private AudioSource _audioSource;
        private float _currentVolume;

        [Header("Кнопки ограничения FPS")]
        [SerializeField] private FPSLimiter _fpsLimiter;

        private void Start()
        {
            PlayerPrefs.SetInt("ShowFPS", 0);

            if (PlayerPrefs.GetInt("ShowFPS") == 1)
                _fpsBox.isOn = true;
            else
                _fpsBox.isOn = false;

            if (!PlayerPrefs.HasKey("Volume"))
            {
                _volumeSlider.value = 0.5f;
                _audioSource.volume = 0.5f;
            }
            else
                _audioSource.volume = PlayerPrefs.GetFloat("Volume");
        }

        private void Update()
        {
            if (_currentVolume != _volumeSlider.value)
            {
                SetMusicVolume();
            }
        }

        public void ShowFps()
        {
            if (_fpsBox.isOn)
            {
                PlayerPrefs.SetInt("ShowFPS", 1);
                _fpsText.gameObject.SetActive(true);
            }
            else
            {
                PlayerPrefs.SetInt("ShowFPS", 0);
                _fpsText.gameObject.SetActive(false);
            }
        }

        public void SetMusicVolume()
        {
            PlayerPrefs.SetFloat("Volume", _volumeSlider.value);
            PlayerPrefs.Save();
            _currentVolume = _volumeSlider.value;
            _audioSource.volume = PlayerPrefs.GetFloat("Volume");
        }

        public void SetFPSLimit(int indexDropdownItem)
        {
            switch (indexDropdownItem)
            {
                case 0:
                    _fpsLimiter.SetFpsLimit(FPSLimiter.FPSLimits.NoLimit); break;
                case 1:
                    _fpsLimiter.SetFpsLimit(FPSLimiter.FPSLimits.Limit20); break;
                case 2:
                    _fpsLimiter.SetFpsLimit(FPSLimiter.FPSLimits.Limit30); break;
                case 3:
                    _fpsLimiter.SetFpsLimit(FPSLimiter.FPSLimits.Limit40); break;
                case 4:
                    _fpsLimiter.SetFpsLimit(FPSLimiter.FPSLimits.Limit60); break;
            }
        }
    }
}
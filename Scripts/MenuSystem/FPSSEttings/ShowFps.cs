using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MainMenu.Settings.Anton
{
    public class ShowFps : MonoBehaviour
    {
        [Header("—сылка на панел с счетчиком FPS")]
        [SerializeField] private TextMeshProUGUI _fpsText;

        private void Update()
        {
            if (PlayerPrefs.GetInt("ShowFPS") == 1)
            {
                InvokeRepeating("GetFPS", 0.8f, 0.8f);
            }
        }

        public void GetFPS()
        {
            _fpsText.text = $"FPS: {(int)(1f / Time.unscaledDeltaTime)}";
        }
    }
}
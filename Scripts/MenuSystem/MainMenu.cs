using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using MainMenu.Settings;

namespace MainMenu.Anton
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private GameObject[] Backgrounds;

        [Space]
        [Space]

        [SerializeField] private GameObject[] Icons;

        [Space]
        [Space]

        [SerializeField] private Sprite[] IconsAtlas;

        [Space]
        [Space]

        [SerializeField] float timerTime = 0.5f;

        [SerializeField] private GameObject _settingsMenuPanel;

        private GameObject Cursor;
        private GraphicRaycaster raycaster;
        private EventSystem eventSystem;
        private float timer = 0;

        private void Start()
        {
            raycaster = GetComponent<GraphicRaycaster>();

            eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                eventSystem = FindFirstObjectByType<EventSystem>();
            }
        }

        private void Update()
        {
            PointerEventData pointerData = new PointerEventData(eventSystem)
            {
                position = Input.mousePosition
            };

            List<RaycastResult> objects = new List<RaycastResult>();
            raycaster.Raycast(pointerData, objects);

            if (objects.Count > 0)
            {
                Cursor.transform.eulerAngles = new Vector3(0, 0, 15);

                if (objects.Count > 1)
                {
                    timer += Time.deltaTime;

                    GameObject selectedGear = objects[0].gameObject?.transform.Find("Icon")?.Find("GearBackground")?.gameObject;

                    for (int j = 0; j < Backgrounds.Length; j++)
                    {
                        if (Backgrounds[j] == selectedGear)
                        {
                            Icons[j].GetComponent<Image>().sprite = IconsAtlas[j + 5];

                            if (timer > timerTime)
                            {
                                selectedGear.transform.eulerAngles -= new Vector3(0, 0, 3) * (j % 2 == 0 ? 1 : -1);

                                if (selectedGear.transform.eulerAngles.z != Mathf.Clamp(selectedGear.transform.eulerAngles.z, -360, 360))
                                    selectedGear.transform.eulerAngles = Vector3.zero;
                            }
                        }
                        else
                        {
                            Icons[j].GetComponent<Image>().sprite = IconsAtlas[j];

                            if (Backgrounds[j].transform.eulerAngles.z != (j % 2 == 0 ? Mathf.Clamp(Backgrounds[j].transform.eulerAngles.z, 15 - 3, 15 + 3) : Mathf.Clamp(Backgrounds[j].transform.eulerAngles.z, 20 - 3, 20 + 3)))
                            {
                                Backgrounds[j].transform.eulerAngles -= new Vector3(0, 0, 6) * (j % 2 == 0 ? -1 : 1);
                            }
                            else
                            {
                                Backgrounds[j].transform.eulerAngles = new Vector3(0, 0, (j % 2 == 0) ? 15f : 20f);
                            }
                        }
                    }
                }
                else
                {
                    ResetState();
                }
            }
            else
            {
                Cursor.transform.eulerAngles = new Vector3(0, 0, 0);
                ResetState();
            }
        }

        public void SetCursor(GameObject cursor)
        {
            Cursor = cursor;
        }

        // Метод для сброса состояния
        private void ResetState()
        {
            if (timer != 0)
                timer = 0;

            for (int i = 0; i < Icons.Length; i++)
            {
                Icons[i].GetComponent<Image>().sprite = IconsAtlas[i];
            }

            for (int i = 0; i < Backgrounds.Length; i++)
            {
                if (Backgrounds[i].transform.eulerAngles.z != (i % 2 == 0 ? Mathf.Clamp(Backgrounds[i].transform.eulerAngles.z, 15 - 3, 15 + 3) : Mathf.Clamp(Backgrounds[i].transform.eulerAngles.z, 20 - 3, 20 + 3)))
                {
                    Backgrounds[i].transform.eulerAngles -= new Vector3(0, 0, 6) * (i % 2 == 0 ? -1 : 1);
                }
                else
                {
                    Backgrounds[i].transform.eulerAngles = new Vector3(0, 0, (i % 2 == 0) ? 15f : 20f);
                }
            }
        }

        public void OpenSettingMenu()
        {
            _settingsMenuPanel.SetActive(true);
            this.gameObject.SetActive(false);
        }

        public void Play()
        {
            SceneManager.LoadScene(1);
        }

        public void Quit()
        {
            Debug.Log("Exit!");
            Application.Quit();
        }
    }
}
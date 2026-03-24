using UnityEngine;
using UnityEngine.UI;

public class FPSLimiter : MonoBehaviour
{
    [SerializeField] private GameObject _fpsDropdownGameObject;
    //private Dropdown _fpsDropdown;

    public enum FPSLimits
    {
        Limit20 = 20,
        Limit30 = 30,
        Limit40 = 40,
        Limit60 = 60,
        NoLimit = 0,
    }

    private void Awake()
    {
        //_fpsDropDown = GetComponent<Dropdown>();

        SetFpsLimit(FPSLimits.NoLimit);
    }

    private void Update()
    {
        // Проверяем каждую frame: появился ли объект выпадающего списка
        GameObject dropdownList = GameObject.Find("Dropdown List");
        if (dropdownList != null)
        {
            Canvas dropCanvas = dropdownList.GetComponent<Canvas>();
            if (dropCanvas != null && dropCanvas.overrideSorting)
            {
                dropCanvas.overrideSorting = false;
            }
        }
    }

    public void SetFpsLimit(FPSLimits limit)
    {
        Application.targetFrameRate = (int)limit;
    }
}


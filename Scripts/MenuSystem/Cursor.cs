using UnityEngine;
using UnityEngine.UI;

namespace MainMenu.Anton
{
    public class Cursor : MonoBehaviour
    {
        [SerializeField] private Sprite cursorSprite;
        private GameObject CursorObj;

        private void Start()
        {
            UnityEngine.Cursor.visible = false;
            CursorObj = new GameObject("Cursor");
            CursorObj.transform.SetParent(transform);
            Image Image = CursorObj.AddComponent<Image>();
            Image.sprite = cursorSprite;
            Image.raycastTarget = false;
            CursorObj.GetComponent<RectTransform>().pivot = new Vector2(0.4f, 1);
            CursorObj.GetComponent<RectTransform>().localScale = new Vector3(0.5f, 0.5f, 1);
            CursorObj.GetComponent<RectTransform>().sizeDelta = new Vector3(156, 256);

            GetComponent<MainMenu>().SetCursor(CursorObj);
        }

        private void Update()
        {
            CursorObj.transform.position = Input.mousePosition;
        }
    }
}

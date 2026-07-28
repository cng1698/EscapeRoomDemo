using UnityEngine;
using UnityEngine.EventSystems;

public class DragZone : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameController GameController;
    public int ZoneIndex;

    public void OnPointerEnter(PointerEventData eventData)
    {
        GameController.ZoneIndex = ZoneIndex;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        GameController.ZoneIndex = -1;
    }
}

using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragItem : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    public GameController GameController;
    public Camera UICamera;
    public int BlockID;
    public void OnBeginDrag(PointerEventData eventData)
    {
        this.GetComponent<Image>().raycastTarget = false;
        GameController.DragItemBlockID = BlockID;
        UpdatePositionWithCamera();
    }
    public void OnDrag(PointerEventData eventData)
    {
        UpdatePositionWithCamera();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        GameController.UseItem();
        this.GetComponent<Image>().raycastTarget = true;
        GameController.DragItemBlockID = -1;
        this.transform.localPosition = Vector3.zero;
    }

    private void UpdatePositionWithCamera()
    {
        Vector3 mousePoint = Input.mousePosition;
        Vector3 newPosition = UICamera.ScreenToWorldPoint(mousePoint);
        
        newPosition.z = 30.0f;
        this.transform.position = newPosition;
    }
}

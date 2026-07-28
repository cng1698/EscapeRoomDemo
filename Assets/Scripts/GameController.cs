using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    public GameObject[] Views;
    public Text InfoText;
    [Header("Item Settings")]
    public Image[] ItemImages;
    public Sprite[] ItemSprites; // 0: Key, 1: DouguBar
    public int DragItemBlockID = -1;
    public int ZoneIndex = -1;
    private int[] ItemIDs; // 當前物品欄位存放的物品ID

    [Header("Door Settings")]
    public Image Door;
    public Sprite[] DoorSprites;
    public Animator DoorAnimator;
    private bool isDoorUnlock;

    [Header("Drawer Settings")]
    public Image Drawer;
    public Sprite[] DrawerSprites;
    private bool isDrawerDownUnlock;

    [Header("Cup Settings")]
    public Image Table;
    public Sprite[] TableSprites;
    public Button KeyButton;
    private bool isKeyBeTaken;

    [Header("Trash Can Settings")]
    public Image TrashCan;
    public Sprite[] TrashCanSprites;
    public Button DouguBarButton;
    private bool isDouguBarBeTaken;

    [Header("ElectBox Settings")]
    public Image ElectBox;
    public Button ElectBoxButton;
    public Sprite[] ElectBoxSprites;
    public GameObject ElectTogglesNode;
    public Transform[] ElectTogglesTransform = new Transform[7];
    public bool[] IsElectToggleOn = new bool[6];
    private bool isElectBoxUnlock;
    private bool[] ElectToggleAnswer = new bool[6] { true, false, false, true, true, true };

    private void Start()
    {
        isDoorUnlock = false;
        isDrawerDownUnlock = false;
        InfoText.text = "";
        KeyButton.gameObject.SetActive(false);
        DouguBarButton.gameObject.SetActive(false);
        ElectTogglesNode.SetActive(false);
        for (int index = 0; index < ItemImages.Length; index++)
        {
            ItemImages[index].gameObject.SetActive(false);
        }
        ItemIDs = new int[ItemImages.Length];
        for (int index = 0; index < ItemIDs.Length; index++)
        {
            ItemIDs[index] = -1;
        }
        // ChangeView(0);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            InfoText.text = "";
        }        
    }

    public void OnClickDoor()
    {
        if (isDoorUnlock) {
            DoorAnimator.Play("DoorOpen");
        }
        else {
            InfoText.text = "門是鎖著的。";
        }
    }

    public void OnClickDrawer(bool isUp)
    {
        if (Drawer.sprite != DrawerSprites[0])
        {
            Drawer.sprite = DrawerSprites[0];
        }
        else if (isUp)
        {
            Drawer.sprite = DrawerSprites[1];
        }
        else
        {
            if (isDrawerDownUnlock) {
                Drawer.sprite = DrawerSprites[2];
            }
            else {
                InfoText.text = "抽屜是鎖著的。";
            }
        }
        
    }

    public void ChangeView(int viewIndex)
    {
        for (int index = 0; index < Views.Length; index++)
        {
            Views[index].SetActive(index == viewIndex);
        }
    }

    public void OnClickCup()
    {
        if (Table.sprite != TableSprites[0])
        {
            Table.sprite = TableSprites[0];
            KeyButton.gameObject.SetActive(false);
        }
        else
        {
            if (!isKeyBeTaken)
            {
                Table.sprite = TableSprites[1];
                KeyButton.gameObject.SetActive(true);
            }
            else
            {
                Table.sprite = TableSprites[2];
            }
        }
    }

    public void OnClickKey()
    {
        isKeyBeTaken = true;
        KeyButton.gameObject.SetActive(false);
        Table.sprite = TableSprites[2];
        ObtainItem(0);
    }

    public void OnClickTrashCan()
    {
        if (TrashCan.sprite != TrashCanSprites[0])
        {
            TrashCan.sprite = TrashCanSprites[0];
            DouguBarButton.gameObject.SetActive(false);
        }
        else
        {
            if (!isDouguBarBeTaken)
            {
                TrashCan.sprite = TrashCanSprites[1];
                DouguBarButton.gameObject.SetActive(true);
            }
            else
            {
                TrashCan.sprite = TrashCanSprites[2];
            }
        }
    }

    public void OnClickDouguBar()
    {
        isDouguBarBeTaken = true;
        DouguBarButton.gameObject.SetActive(false);
        TrashCan.sprite = TrashCanSprites[2];
        ObtainItem(1);
    }

    public void OnClickElectBox()
    {
        if (!isElectBoxUnlock)
        {
            InfoText.text = "電箱生鏽了。";
        }
    }

    public void OpenElctBox()
    {
        ElectTogglesNode.SetActive(true);
        ElectBoxButton.gameObject.SetActive(false);
        isElectBoxUnlock = true;
        ElectBox.sprite = ElectBoxSprites[1];
    }

    public void OnClickElectToggle(int ToggleIndex)
    {
        Transform transform = ElectTogglesTransform[ToggleIndex];
        IsElectToggleOn[ToggleIndex] = !IsElectToggleOn[ToggleIndex];
        transform.localPosition = new Vector3(
            transform.localPosition.x,  
            -transform.localPosition.y,
            transform.localPosition.z
        );
        if (isDoorUnlock)
        {
            OnClickMainElectToggle();
        }
    }

    public void OnClickMainElectToggle()
    {
        Transform MainToggleTransform = ElectTogglesTransform[6];
        if (!CheckElectOpened())
        {
            DoErrorElectPair();
        }
        else
        {
            isDoorUnlock = !isDoorUnlock;
            MainToggleTransform.localPosition = new Vector3(
                MainToggleTransform.localPosition.x,
                -MainToggleTransform.localPosition.y,
                MainToggleTransform.localPosition.z
            );
            if (isDoorUnlock)
            {
                InfoText.text = "電梯門開了！";
            }
            else
            {
                InfoText.text = "電梯門關上了！";
            }
        }
    }

    public void UseItem()
    {
        int UseItemID = ItemIDs[DragItemBlockID];
        if (DragItemBlockID == -1 || ZoneIndex == -1)
        {
            return;
        }
        else if (ZoneIndex == 0 && UseItemID == 0) // Use Key on Drawer
        {
            isDrawerDownUnlock = true;
            InfoText.text = "抽屜解鎖了！";
            RearrangeItems(DragItemBlockID);
        }
        else if (ZoneIndex == 1 && UseItemID == 1) // Use DouguBar on ElectBox
        {
            OpenElctBox();
            InfoText.text = "電箱打開了！";
            RearrangeItems(DragItemBlockID);
        }
        else
        {
            InfoText.text = "這樣好像沒用...";
        }
    }

    private void RearrangeItems(int UseItemBlockID)
    {
        for(int index = UseItemBlockID; index < ItemImages.Length; index++)
        {
            if (index == ItemImages.Length - 1)
            {
                ItemImages[index].gameObject.SetActive(false);
                ItemIDs[index] = -1;
                break;
            }
            else
            {    
                ItemIDs[index] = ItemIDs[index + 1];
                if (ItemIDs[index] >= 0)
                {
                    ItemImages[index].sprite = ItemSprites[ItemIDs[index]];
                }
                else
                {
                    ItemImages[index].gameObject.SetActive(false);
                }
            }
        }
    }

    private void DoErrorElectPair()
    {
        Transform MainToggleTransform = ElectTogglesTransform[6];
        InfoText.text = "配電組合錯誤！";
        isDoorUnlock = false;
        MainToggleTransform.localPosition = new Vector3(
            MainToggleTransform.localPosition.x,
            math.abs(MainToggleTransform.localPosition.y),
            MainToggleTransform.localPosition.z
        );
    }

    private bool CheckElectOpened()
    {
        for (int index = 0; index < IsElectToggleOn.Length; index++)
        {
            if (IsElectToggleOn[index] != ElectToggleAnswer[index])
            {
                return false;
            }
        }
        return true;
    }

    private void ObtainItem(int itemIndex)
    {
        for (int index = 0; index < ItemImages.Length; index++)
        {
            GameObject ItemImageObject = ItemImages[index].gameObject;
            if (!ItemImageObject.activeSelf)
            {
                ItemImages[index].sprite = ItemSprites[itemIndex];
                ItemIDs[index] = itemIndex;
                ItemImageObject.SetActive(true);
                break;
            }
        }
    }

}
using UnityEngine;

public class DoorOpen : MonoBehaviour
{
    public GameController gameController;

    public void OpenDoorAnimationEnd()
    {
        gameController.ChangeView(3);
    }
}

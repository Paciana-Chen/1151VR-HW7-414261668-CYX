
using UnityEngine;

public class ArrowController : MonoBehaviour
{
    public PlayerController player;

    // 左箭頭
    public void OnLeftClick()
    {
        if (player == null)
        {
            Debug.LogError("Player 尚未指定！");
            return;
        }

        player.MoveLeft();
        Debug.Log("Left Button Clicked");
    }

    // 右箭頭
    public void OnRightClick()
    {
        if (player == null)
        {
            Debug.LogError("Player 尚未指定！");
            return;
        }

        player.MoveRight();
        Debug.Log("Right Button Clicked");
    }
}

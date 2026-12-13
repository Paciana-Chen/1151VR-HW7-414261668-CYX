
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemController : MonoBehaviour
{
    public float dropSpeed = 3.0f;
    public float destroyY = -5.0f;

    void Update()
    {
        // 讓硬幣往下掉落
        transform.Translate(
            Vector3.down * this.dropSpeed * Time.deltaTime,
            Space.World
        );

        // 超出遊戲範圍就刪除
        if (transform.position.y < this.destroyY)
        {
            Destroy(gameObject);
        }
    }
}

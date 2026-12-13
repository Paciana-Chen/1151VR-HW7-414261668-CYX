
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemGenerator : MonoBehaviour
{
    public GameObject goldPrefab;
    public GameObject silverPrefab;
    public GameObject bronzePrefab;

    // 產生設定
    public float interval = 1.0f;
    public float dropSpeed = 3.0f;

    // 產生位置
    public float minX = -5.0f;
    public float maxX = 5.0f;
    public float spawnY = 8.0f;
    public float spawnZ = 0.0f;

    // 超出範圍後刪除
    public float destroyY = -5.0f;

    // 硬幣產生比例
    public int goldRate = 20;
    public int silverRate = 30;
    public int bronzeRate = 50;

    float delta = 0;

    void Update()
    {
        delta += Time.deltaTime;

        if (delta >= interval)
        {
            delta = 0;
            GenerateItem();
        }
    }

    void GenerateItem()
    {
        int totalRate = goldRate + silverRate + bronzeRate;

        if (totalRate <= 0)
            return;

        int dice = Random.Range(1, totalRate + 1);

        GameObject item;

        if (dice <= goldRate)
        {
            item = goldPrefab;
        }
        else if (dice <= goldRate + silverRate)
        {
            item = silverPrefab;
        }
        else
        {
            item = bronzePrefab;
        }

        if (item == null)
        {
            Debug.LogError("硬幣 Prefab 尚未指定！");
            return;
        }

        float x = Random.Range(minX, maxX);

        Vector3 spawnPosition = new Vector3(
            x,
            spawnY,
            spawnZ
        );

        GameObject coin = Instantiate(
            item,
            spawnPosition,
            item.transform.rotation
        );

        ItemController controller =
            coin.GetComponent<ItemController>();

        if (controller != null)
        {
            controller.dropSpeed = dropSpeed;
            controller.destroyY = destroyY;
        }
        else
        {
            Debug.LogError("硬幣缺少 ItemController！");
            Destroy(coin);
        }
    }
}

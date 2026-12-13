
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text moneyText;
    public TMP_Text timerText;
    public TMP_Text gameOverText;

    [Header("Game Objects")]
    public ItemGenerator generator;
    public PlayerController player;

    [Header("Game Settings")]
    public float gameTime = 60.0f;

    int money = 0;
    float time;
    bool isGameOver = false;

    void Start()
    {
        time = gameTime;

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }

        UpdateUI();
    }

    void Update()
    {
        if (isGameOver)
        {
            return;
        }

        time -= Time.deltaTime;

        if (time <= 0)
        {
            time = 0;
            EndGame();
        }

        UpdateUI();
    }

    // 增加金錢
    public void AddMoney(int amount)
    {
        if (isGameOver)
        {
            return;
        }

        money += amount;
        UpdateUI();
    }

    // 更新 UI
    void UpdateUI()
    {
        if (moneyText != null)
        {
            moneyText.text = "Money: $" + money;
        }

        if (timerText != null)
        {
            timerText.text = "Time: " + time.ToString("F1");
        }
    }

    // 遊戲結束
    void EndGame()
    {
        isGameOver = true;

        if (generator != null)
        {
            generator.enabled = false;
        }

        if (player != null)
        {
            player.enabled = false;
        }

        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = "GAME OVER!";
        }

        Debug.Log("遊戲結束！最終金額：" + money);
    }
}

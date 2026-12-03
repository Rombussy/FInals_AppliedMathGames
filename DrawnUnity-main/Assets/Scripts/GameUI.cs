using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class GameUI : MonoBehaviour
{
    public static GameUI Instance;

    public TextMeshProUGUI hpText;
    public TextMeshProUGUI timerText;
    public int maxHP = 3;
    private int currentHP;
    private float elapsedTime;
    private bool gameOver;

    void Awake()
    {
        Instance = this;
        currentHP = maxHP;
        elapsedTime = 0f;
        gameOver = false;
        UpdateHPText();
        UpdateTimerText();
    }

    void Update()
    {
        if (gameOver == false)
        {
            elapsedTime = elapsedTime + Time.deltaTime;
            UpdateTimerText();
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(1);
        }
    }

    public void TakeDamage(int amount)
    {
        if (gameOver == true)
        {
            return;
        }

        currentHP = currentHP - amount;

        if (currentHP < 0)
        {
            currentHP = 0;
        }

        UpdateHPText();

        if (currentHP == 0)
        {
            gameOver = true;
        }
    }

    public void AddLife()
    {
        currentHP = currentHP + 1;
        UpdateHPText();
    }

    public void Kill()
    {
        currentHP = 0;
        UpdateHPText();
        gameOver = true;
    }

    private void UpdateHPText()
    {
        if (hpText != null)
        {
            hpText.text = "HP: " + currentHP.ToString() + " / " + maxHP.ToString();
        }
    }

    private void UpdateTimerText()
    {
        if (timerText != null)
        {
            timerText.text = "Time: " + elapsedTime.ToString("F1") + "s";
        }
    }
}
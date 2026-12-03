using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUI : MonoBehaviour
{
    public static GameUI Instance;

    public TextMeshProUGUI hpText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI messageText;
    public int maxHP = 3;
    public bool invincible;

    private int currentHP;
    private float elapsedTime;
    private float invincibleTime;
    private bool gameOver;
    private bool won;
    private bool restarting;

    void Awake()
    {
        Instance = this;
        currentHP = maxHP;
        elapsedTime = 0f;
        invincibleTime = 0f;
        invincible = false;
        gameOver = false;
        won = false;
        restarting = false;

        if (messageText != null)
        {
            messageText.text = "";
        }

        UpdateHPText();
        UpdateTimerText();
    }

    void Update()
    {
        if (gameOver == false && won == false)
        {
            elapsedTime = elapsedTime + Time.deltaTime;
            UpdateTimerText();
        }

        if (invincible == true)
        {
            invincibleTime = invincibleTime - Time.deltaTime;

            if (invincibleTime <= 0f)
            {
                invincible = false;
                UpdateHPText();
            }
        }
    }

    public void MakeInvincible(float duration)
    {
        invincible = true;
        invincibleTime = duration;
        UpdateHPText();
    }

    public void Win()
    {
        if (gameOver == true || won == true)
        {
            return;
        }

        won = true;

        if (messageText != null)
        {
            messageText.text = "YOU WIN!";
        }
    }

    public void TakeDamage(int amount)
    {
        if (gameOver == true || won == true)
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
            RestartGame();
        }
    }

    public void AddLife()
    {
        currentHP = currentHP + 1;

        if (currentHP > 0)
        {
            gameOver = false;
        }

        UpdateHPText();
    }

    public void Kill()
    {
        if (won == true || gameOver == true)
        {
            return;
        }

        currentHP = 0;
        UpdateHPText();
        gameOver = true;
        RestartGame();
    }

    private void RestartGame()
    {
        if (restarting == true)
        {
            return;
        }

        restarting = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void UpdateHPText()
    {
        if (hpText != null)
        {
            string text = "HP: " + currentHP.ToString() + " / " + maxHP.ToString();

            if (invincible == true)
            {
                text = text + "  INVINCIBLE";
            }

            hpText.text = text;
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
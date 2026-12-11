using UnityEngine;
using TMPro;

public class RoundTimer : MonoBehaviour
{
    [Header("References")]
    public PlayerController player;
    public EnemyController enemy;

    public TextMeshProUGUI timerText;
    public TextMeshProUGUI roundText;
    public TextMeshProUGUI resultText;

    [Header("Round Settings")]
    public float roundTime = 60f;
    public int maxRounds = 2;

    float currentTime;
    int currentRound = 1;

    bool roundActive = false;

    void Start()
    {
        StartRound();
    }

    void Update()
    {
        if (!roundActive) return;

        currentTime -= Time.deltaTime;
        timerText.text = Mathf.Ceil(currentTime).ToString();

        if (currentTime <= 0)
        {
            currentTime = 0;
            EndRoundByTime();
        }

        // KO check
        if (player.CurrentHealth <= 0 || enemy.CurrentHealth <= 0)
        {
            EndRoundByKO();
        }
    }

    // ---------------- ROUND FLOW ----------------

    void StartRound()
    {
        roundActive = true;
        currentTime = roundTime;

        roundText.text = "ROUND " + currentRound;
        resultText.text = "";

        UnfreezeCharacters();
    }

    void EndRoundByTime()
    {
        roundActive = false;
        FreezeCharacters();

        if (player.CurrentHealth > enemy.CurrentHealth)
            resultText.text = "PLAYER WINS";
        else if (enemy.CurrentHealth > player.CurrentHealth)
            resultText.text = "ENEMY WINS";
        else
            resultText.text = "DRAW";

        Invoke(nameof(NextRound), 2f);
    }

    void EndRoundByKO()
    {
        roundActive = false;
        FreezeCharacters();

        if (player.CurrentHealth > 0)
            resultText.text = "PLAYER KO!";
        else
            resultText.text = "ENEMY KO!";

        Invoke(nameof(NextRound), 2f);
    }

    void NextRound()
    {
        currentRound++;

        if (currentRound > maxRounds)
        {
            resultText.text = "MATCH OVER";
            return;
        }

        ResetHealth();
        StartRound();
    }

    // ---------------- UTILS ----------------

    void FreezeCharacters()
    {
        player.enabled = false;
        enemy.enabled = false;
    }

    void UnfreezeCharacters()
    {
        player.enabled = true;
        enemy.enabled = true;
    }

    void ResetHealth()
    {
        player.health = player.MaxHealth;
        enemy.health = 100; // or enemy.maxHealth if you add one
    }
}
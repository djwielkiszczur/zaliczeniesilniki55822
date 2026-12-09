using TMPro;
using UnityEngine;

public class UI_StatisticPanel : MonoBehaviour
{
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI coinText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        GameSession gameSession = GameSession.Instance;
        PlayerHealth playerHealth = gameSession.player.GetComponent<PlayerHealth>();    
        PlayerCoin playerCoin = gameSession.player.GetComponent<PlayerCoin>();
        playerHealth.OnAddHealth += PlayerHealth_OnAddHealth;
        playerHealth.OnHealthInnit += PlayerHealth_OnHealthInnit;
        playerCoin.OnCoinInit += PlayerCoin_OnCoinInit;
        playerCoin.OnCoinAdd += PlayerCoin_OnCoinAdd;
    }

    private void PlayerCoin_OnCoinAdd(int obj)
    {
        ModifyCoinText(obj);
    }

    private void PlayerCoin_OnCoinInit(int obj)
    {
        ModifyCoinText(obj);
    }

    private void ModifyCoinText(int obj)
    {
        coinText.text = "Coins: " + obj.ToString();
    }

    private void PlayerHealth_OnHealthInnit(int health)
    {
        ModifyHealthText(health);
    }

    private void PlayerHealth_OnAddHealth(int health)
    {
        ModifyHealthText(health);
    }

    private void ModifyHealthText(int health)
    {
        healthText.text = "Health: " + health.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

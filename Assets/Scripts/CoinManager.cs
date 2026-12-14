
using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public int totalCoins = 30;

    private int currentCoins = 0;

    public TMP_Text coinText;

    void Start()
    {
        UpdateUI();
    }

    public void AddCoin()
    {
        currentCoins++;

        UpdateUI();

        Debug.Log("Đã nhặt xu: " + currentCoins);
    }

    void UpdateUI()
    {
        if (coinText != null)
        {
            coinText.text = "Coin: " + currentCoins + "/" + totalCoins;
        }
    }
}

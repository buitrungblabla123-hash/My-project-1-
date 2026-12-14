
using UnityEngine;

public class Coin : MonoBehaviour
{
    private bool collected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            CoinManager manager = FindFirstObjectByType<CoinManager>();

            if (manager != null)
            {
                manager.AddCoin();
            }
            else
            {
                Debug.LogError("Không tìm thấy CoinManager!");
            }

            Destroy(gameObject);
        }
    }
}

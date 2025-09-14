using UnityEngine;

public class Coin : MonoBehaviour
{

     public int coinValue = 1; // Valor da moeda

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger ativou");

        if (other.CompareTag("Player")) // Só o jogador pega
        {
            score.instance.AddScore(coinValue); // Soma pontos
            Destroy(gameObject); // Remove moeda da cena
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

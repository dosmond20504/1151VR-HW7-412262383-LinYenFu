using UnityEngine;
namespace HW7 {
public class CoinFactory : MonoBehaviour {
    public GameDirector director;
    public Coin goldPrefab, silverPrefab, copperPrefab;
    public Transform liveCoins;
    [Min(.1f)] public float interval = .65f;
    [Min(.1f)] public float speed = 3.4f;
    [Min(0)] public float goldRate = .15f, silverRate = .3f, copperRate = .55f;
    public float minX = -6, maxX = 6, spawnY = 9;
    float countdown = .4f;
    void Update() {
        if (!director.Running) return;
        countdown -= Time.deltaTime;
        if (countdown > 0) return;
        countdown = Mathf.Max(.1f, interval);
        float total = Mathf.Max(0,goldRate) + Mathf.Max(0,silverRate) + Mathf.Max(0,copperRate);
        if (total <= 0) return;
        float choice = Random.value * total;
        Coin prefab = choice < Mathf.Max(0,goldRate) ? goldPrefab
            : choice < Mathf.Max(0,goldRate) + Mathf.Max(0,silverRate) ? silverPrefab : copperPrefab;
        if (!prefab) return;
        Coin coin = Instantiate(prefab, new Vector3(Random.Range(minX,maxX),spawnY,0), Quaternion.identity, liveCoins);
        coin.Initialize(director, Mathf.Max(.1f,speed));
    }
    public void ClearCoins() {
        foreach (Transform coin in liveCoins) { coin.gameObject.SetActive(false); Destroy(coin.gameObject); }
    }
}}

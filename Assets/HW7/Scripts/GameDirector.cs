using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace HW7 {
public class GameDirector : MonoBehaviour {
    [Min(1)] public float duration = 60;
    public Text moneyText, timerText, feedbackText, resultText;
    public GameObject endPanel;
    public CoinFactory factory;
    public PlayerController player;
    public AudioSource speaker;
    public AudioClip catchSound;
    public bool Running { get; private set; }
    public int Money { get; private set; }
    float remaining, feedbackUntil;
    readonly int[] counts = new int[3];
    void Awake() {
        remaining = duration; Running = true; Money = 0;
        endPanel.SetActive(false); RefreshUI();
    }
    void Update() {
        if (GameInput.RestartPressed()) { RestartGame(); return; }
        if (!Running) return;
        remaining = Mathf.Max(0, remaining - Time.deltaTime);
        RefreshUI();
        if (remaining <= 0) {
            Running = false; player.ClearInput();
            factory.ClearCoins(); endPanel.SetActive(true);
            resultText.text = "TIME'S UP!\n\nTOTAL  $" + Money.ToString("N0")
                + "\n\nGOLD " + counts[0] + "   SILVER " + counts[1] + "   COPPER " + counts[2];
        } else if (Time.time > feedbackUntil) feedbackText.text = "Catch the coins before they fall!";
    }
    public void AddCoin(int value, int kind) {
        if (!Running || remaining <= 0) return;
        Money += value; counts[Mathf.Clamp(kind, 0, 2)]++;
        feedbackText.text = "+$" + value.ToString("N0"); feedbackUntil = Time.time + .7f;
        if (speaker && catchSound) speaker.PlayOneShot(catchSound, .45f);
        RefreshUI();
    }
    void RefreshUI() {
        moneyText.text = "MONEY  $" + Money.ToString("N0");
        timerText.text = "TIME  " + Mathf.CeilToInt(remaining);
        timerText.color = remaining <= 10 ? new Color(1,.4f,.3f) : Color.white;
    }
    public void RestartGame() { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
}}

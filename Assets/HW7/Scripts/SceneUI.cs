using UnityEngine;
using UnityEngine.UI;
namespace HW7 {
public class SceneUI : MonoBehaviour {
    public GameDirector director;
    public Button restartButton;
    void Awake() {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        foreach (Text text in GetComponentsInChildren<Text>(true)) text.font = font;
        restartButton.onClick.AddListener(director.RestartGame);
    }
    void OnDestroy() { if (restartButton && director) restartButton.onClick.RemoveListener(director.RestartGame); }
}}

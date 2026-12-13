using UnityEngine;
namespace HW7 {
[RequireComponent(typeof(Camera))]
public class CameraFraming : MonoBehaviour {
    public float minimumSize = 6.3f, minimumHalfWidth = 7.5f;
    Camera view;
    void Awake() { view = GetComponent<Camera>(); }
    void LateUpdate() { view.orthographicSize = Mathf.Max(minimumSize, minimumHalfWidth / Mathf.Max(.1f,view.aspect)); }
}}

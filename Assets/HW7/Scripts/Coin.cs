using UnityEngine;
namespace HW7 {
[RequireComponent(typeof(Rigidbody))]
public class Coin : MonoBehaviour {
    public int value = 10;
    [Range(0,2)] public int kind = 2;
    [Min(.1f)] public float speed = 3.4f;
    public float destroyBelowY = -2;
    public Transform visual;
    GameDirector director;
    Rigidbody body;
    bool collected;
    void Awake() { body = GetComponent<Rigidbody>(); }
    public void Initialize(GameDirector owner, float fallSpeed) { director = owner; speed = fallSpeed; }
    void FixedUpdate() {
        if (collected || !director || !director.Running) return;
        body.MovePosition(body.position + Vector3.down * speed * Time.fixedDeltaTime);
        if (body.position.y < destroyBelowY) Destroy(gameObject);
    }
    void Update() {
        if (visual && director && director.Running && !collected)
            visual.localRotation = Quaternion.Euler(0, Mathf.Sin(Time.time*2.5f + transform.position.x)*25, 0);
    }
    public bool TryCollect() {
        if (collected || !director || !director.Running) return false;
        collected = true;
        foreach (Collider part in GetComponentsInChildren<Collider>()) part.enabled = false;
        Destroy(gameObject); return true;
    }
}}

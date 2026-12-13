using UnityEngine;
namespace HW7 {
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour {
    public GameDirector director;
    public Transform visual;
    [Min(.1f)] public float moveSpeed = 8;
    public float minX = -6, maxX = 6;
    Rigidbody body;
    bool leftHeld, rightHeld;
    void Awake() { body = GetComponent<Rigidbody>(); }
    void FixedUpdate() {
        if (!director.Running) return;
        float touch = (rightHeld ? 1 : 0) - (leftHeld ? 1 : 0);
        float axis = Mathf.Clamp(GameInput.Horizontal() + touch, -1, 1);
        Vector3 target = body.position;
        target.x = Mathf.Clamp(target.x + axis * moveSpeed * Time.fixedDeltaTime, minX, maxX);
        body.MovePosition(target);
        if (visual) visual.localRotation = Quaternion.Slerp(visual.localRotation,
            Quaternion.Euler(0,0,-axis*8), 12*Time.fixedDeltaTime);
    }
    public void SetHeld(int direction, bool held) {
        if (direction < 0) leftHeld = held; else rightHeld = held;
    }
    public void ClearInput() { leftHeld = rightHeld = false; }
    void OnApplicationFocus(bool focus) { if (!focus) ClearInput(); }
    void OnDisable() { ClearInput(); }
    void OnTriggerEnter(Collider other) {
        if (!director.Running) return;
        Coin coin = other.GetComponentInParent<Coin>();
        if (coin && coin.TryCollect()) director.AddCoin(coin.value, coin.kind);
    }
}}

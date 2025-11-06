using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using System;

public class RippleController : MonoBehaviour
{
    public event Action<RippleController> OnDestroyed;
    [SerializeField] public float lifeTime = 1.5f; // 外周到達までの秒数
    private float spawnTime;
    private RectTransform rt;
    [SerializeField] public Vector3 startScale = new Vector3 (0.5f, 0.5f, 0.5f);
    [SerializeField] public Vector3 targetScale = new Vector3(10.0f,10.0f,10.0f);

    // 消えるときに通知を行うためのイベント
    public event Action<RippleController> OnMissed;

    private bool isClicked = false; // クリックで消されたか判定するための関数
    private bool isProcessed = false;

    private void Awake()
    {
        rt = GetComponent<RectTransform>();
    }

    public void Intialize(float now) { spawnTime = now; }

    void Update()
    {
        if (isProcessed) return;

        // 円の拡大処理
        float t = (Time.time - spawnTime) / lifeTime; // 0..1
        t = Mathf.Clamp01(t);
        Vector3 scale = Vector3.Lerp(startScale, targetScale,t);
        rt.localScale = scale;

        // 外周到達&クリックされてなければミス
       if(t >= 1f && !isClicked)
       {
            OnMissed?.Invoke(this);
       }
    }

    // サークルの進行度を返す
    public float GetProgress()
    {
        float t = (Time.time - spawnTime)/lifeTime;
        return Mathf.Clamp01(t);
    }

    // クリックされたときに呼ぶ
    public void MarkAsClicked()
    {
        if (isProcessed) return;
        isClicked = true;
    }
}

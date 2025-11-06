using NUnit.Framework;
using System;
using UnityEngine;
using System.Collections.Generic;

public class CircleSpawner : MonoBehaviour
{
    /// <summary>
    /// CircleSpwaner設定　クリック処理
    /// </summary>

    [SerializeField] private GameObject circlePrefab;
    [SerializeField] private float minspawnTime = 0.5f;
    [SerializeField] private float maxspawnTime = 2f;

    [Header("音関連")]
    [SerializeField] private AudioSource AudioSource;
    [SerializeField] private AudioClip PerfectClip;
    [SerializeField] private AudioClip GoodClip;
    [SerializeField] private AudioClip MissClip;
    [SerializeField] private AudioClip SpwanClip;

    private float timer;
    // 生成されたサークルをリストに格納するための関数
    private List<RippleController> activeCircles = new List<RippleController>();

    void Start()
    {
        ResetTimer();
    }

    void Update()
    {
        // スポーンタイム更新
        timer -= Time.deltaTime;

        if (timer < 0f)
        {
            SpawnCircle();
            ResetTimer();
        }

        // 左クリック検知
        if(Input.GetMouseButtonDown(0))
        {
            CheckCircleHit();
        }
    }

    // Circleスポーン設定
    private void SpawnCircle()
    {
        var go = Instantiate(circlePrefab,transform);
        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;

        if (AudioSource && SpwanClip)
        {
            AudioSource.PlayOneShot(SpwanClip);
        }

        var rc = go.GetComponent<RippleController>();
        if (rc != null)
        {
            rc.Intialize(Time.time);

            // ミス通知を登録
            rc.OnMissed += HandleMiss;

            // 生成したサークルをリストに追加
            activeCircles.Add(rc);
        }
    }

    // ミスになったとき呼ばれる
    private void HandleMiss(RippleController missedCircle)
    {
        if(activeCircles.Contains(missedCircle))
        {
            activeCircles.Remove(missedCircle);
        }

        if(missedCircle != null)
        {
            if(AudioSource && MissClip)
            {
                AudioSource.PlayOneShot(MissClip);
            }
            Destroy(missedCircle.gameObject);
        }

        //Camera.main.GetComponent<CameraShake>()?.Shake(0.2f, 0.3f);

        GameManager.instance.AddScore(0); // ミスなのでスコアなし
       // 判定UIを表示
        FindAnyObjectByType<JugementTextUI>()?.ShowJudgment("MISS");
    }

    // 次のスポーンまでの時間をリセット
    private void ResetTimer()
    {
        timer = UnityEngine.Random.Range(minspawnTime, maxspawnTime);
    }

    // クリック判定
    private void CheckCircleHit()
    {
        if(activeCircles.Count == 0) return;

        RippleController closest = null;
        float smallestDiff = float.MaxValue;

        // 一番判定が近いサークルを探す
        foreach (var circle in activeCircles)
        {
            if(circle == null) continue;

            float diff = Mathf.Abs(circle.GetProgress() - 1.0f);
            if(diff < smallestDiff)
            {
                smallestDiff = diff;
                closest = circle;
            }
        }

        if(closest != null)
        {
            // 判定処理
            string result;
            int addScore = 0;
            AudioClip clipToplay = null;

            if (smallestDiff < 0.05f)
            {
                result = "PERFECT";
                addScore = 300;
                clipToplay = PerfectClip;
            }
            else if(smallestDiff < 0.15f)
            {
                result = "GOOD";
                addScore = 100;
                clipToplay = GoodClip;
            }
            else
            {
                result = "MISS";
                addScore = 0;
                clipToplay = MissClip;
            }

            // 音の再生
            if (AudioSource && clipToplay)
            {
                AudioSource.PlayOneShot(clipToplay);
            }


            Debug.Log($"ヒットしたサークル:{closest.name},判定差: {smallestDiff:F2}");
            // 見た目確認用
            closest.GetComponent<UnityEngine.UI.Image>().color = Color.green;

            // クリック済みフラグを立てる
            closest.MarkAsClicked();

            // スコア加算
            GameManager.instance.AddScore(addScore);

            // 判定UIを表示
            FindAnyObjectByType<JugementTextUI>()?.ShowJudgment(result);
            Debug.Log($"判定文字を表示: {result}");

            // 実際の処理
            activeCircles.Remove(closest);
            Destroy(closest.gameObject);
        }
    }
}

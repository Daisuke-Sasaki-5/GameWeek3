using UnityEngine;
using TMPro;
using System.Collections;
using System;

public class JugementTextUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI judgementText;
    [SerializeField] private float displayTime = 0.5f; // 文字が出てる時間

    private Coroutine currentcoroutine;

    public void ShowJudgment(string result)
    {
        if (currentcoroutine != null) StopCoroutine(currentcoroutine);

        currentcoroutine = StartCoroutine(ShowRoutine(result));
    }

    private IEnumerator ShowRoutine(string result)
    {
        // テキスト設定と色設定
        judgementText.text = result;

        switch(result)
        {
            case "PERFECT":
                judgementText.color = Color.yellow;
                break;
            case "GOOD":
                judgementText.color = Color.cyan;
                break;
            case "MISS":
                judgementText.color = Color.red;
                break;
        }

        // 表示
        judgementText.enabled = true;
        yield return new WaitForSeconds(displayTime);

        // 消す
        judgementText.text = " ";
        currentcoroutine = null;
    }
}

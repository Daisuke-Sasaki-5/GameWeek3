using UnityEngine;

public class ClickJudge : MonoBehaviour
{
    [SerializeField] private RectTransform JudgeCircle;
    [SerializeField] private float judgeRange = 100f;

    private void Update()
    {
        Vector2 clickPos = Input.mousePosition;
        GameObject[]  ripples = GameObject.FindGameObjectsWithTag("Ripple");

        GameObject nearrest = null;
        float nearrestDist = float.MaxValue;

        foreach (var r in ripples)
        {
            RectTransform rt = r.GetComponent<RectTransform>();
            if(rt == null) continue;

            Vector2 rippleScreenPos = RectTransformUtility.WorldToScreenPoint(null, rt.position);
            float dist = Vector2.Distance(clickPos, rippleScreenPos);

            if(dist < nearrestDist)
            {
                nearrestDist = dist;
                nearrest = r;
            }
        }

        if (nearrest != null && nearrestDist < judgeRange)
        {
            Debug.Log("”»’è¬Œ÷");
            Destroy(nearrest);
        }
        else
        {
            Debug.Log("ƒ~ƒX");
        }
    }
}

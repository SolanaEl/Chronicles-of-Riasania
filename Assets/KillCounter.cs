using TMPro;
using UnityEngine;

public class KillCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text counterText;

    private int killCount;

    void Start()
    {
        if (counterText == null)
        {
            GameObject killObj = GameObject.Find("KillCounterText");
            if (killObj != null)
                counterText = killObj.GetComponent<TMP_Text>();
        }

        UpdateDisplay();
    }

    public void AddKill()
    {
        killCount++;
        UpdateDisplay();
    }

    void UpdateDisplay()
    {
        if (GameHUD.Instance != null)
            GameHUD.Instance.SetKills(killCount);
    }

    public int GetKillCount() => killCount;

    public void SetKillCount(int count)
    {
        killCount = Mathf.Max(0, count);
        UpdateDisplay();
    }
}

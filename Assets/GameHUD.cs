using TMPro;
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    public static GameHUD Instance { get; private set; }

    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text killsText;
    [SerializeField] private TMP_Text pranikText;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        HideVolnaSprite();
        AutoFindTexts();
        RefreshAllCounters(1, 0, 0);
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void HideVolnaSprite()
    {
        GameObject volna = GameObject.Find("Volna");
        if (volna != null)
            volna.SetActive(false);
    }

    void AutoFindTexts()
    {
        if (waveText == null)
        {
            GameObject waveObj = GameObject.Find("WaveCounterText");
            if (waveObj != null)
                waveText = waveObj.GetComponent<TMP_Text>();
        }

        if (killsText == null)
        {
            GameObject killObj = GameObject.Find("KillCounterText");
            if (killObj != null)
                killsText = killObj.GetComponent<TMP_Text>();
        }

        if (pranikText == null)
        {
            GameObject pranikObj = GameObject.Find("PranikCounterText");
            if (pranikObj != null)
                pranikText = pranikObj.GetComponent<TMP_Text>();
        }
    }

    public void SetWave(int wave)
    {
        if (waveText != null)
            waveText.text = wave.ToString();
    }

    public void SetKills(int kills)
    {
        if (killsText != null)
            killsText.text = kills.ToString();
    }

    public void SetPraniks(int count)
    {
        if (pranikText != null)
            pranikText.text = count.ToString();
    }

    public void RefreshAllCounters(int wave, int kills, int praniks)
    {
        SetWave(wave);
        SetKills(kills);
        SetPraniks(praniks);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    public int Score;
    public TextMeshProUGUI ScoreText;
    public int Best;
    public TextMeshProUGUI BestText;
    public static UiManager Instance;
    public GameObject failpanal;
    public GameObject gamepanal;
    public TextMeshProUGUI scoredisplay;
    public TextMeshProUGUI bestscoredisplay;
    public GameObject newbestscore;
    public bool newbest;
    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        failpanal.SetActive(false);
        newbestscore.SetActive(false);
        Score = 0;
        ScoreText.text = Score.ToString();
        PlayerPrefs.GetInt("BestScore", 0);
        BestText.text = PlayerPrefs.GetInt("BestScore", 0).ToString();
        if (AdManager.instance)
        {
            AdManager.instance.showBannerAd();
            AdManager.instance.loadInterstitial();
        }
    }
    void Update()
    {

    }
    public void AddScore()
    {
        Score++;
        ScoreText.text = Score.ToString();
    }
    public void BestScoreSetting()
    {
        failpanal.SetActive(true);
        gamepanal.SetActive(false);
        scoredisplay.text = Score.ToString();
        bestscoredisplay.text = PlayerPrefs.GetInt("BestScore", 0).ToString();
        if (PlayerPrefs.GetInt("BestScore", 0) < Score)
        {
            PlayerPrefs.SetInt("BestScore", Score);
            newbestscore.SetActive(true);
        }
        if (AdManager.instance)
        {
            AdManager.instance.showInterstitial();
        }

    }
    public IEnumerator openfailpanel()
    {
        yield return new WaitForSeconds(1);
        BestScoreSetting();
    }
    public void retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

using UnityEngine;
using TMPro;
using System.Collections;

public class CourseManager : MonoBehaviour
{
    public GameObject[] holeObjects;
    public Transform[] holeStartPositions;
    public int[] holePars;
    public TMP_Text holeNumberText, parText, totalScoreText, streakText, streakFeedbackText;
    public GameObject hudPanel, finalResultsPanel;
    public TMP_Text finalResultsText;
    public PowerController powerController;
    public bool proceduralCourses = true;
    public int startingStrokes = 10, maximumReserve = 12;
    private ProceduralCourse generator;
    private int holeNumber = 1, reserve, spent, score, completed, streak, bestStreak, totalStrokes;
    private bool running, holeDone, waterHit;
    private const string HighScoreKey = "SPINI_EndlessHighScore";
    void Start()
    {
        generator = new ProceduralCourse(this);
        reserve = startingStrokes;
        if(finalResultsPanel != null) finalResultsPanel.SetActive(false);
        LoadHole(0);
    }
    public void RestartCourse()
    {
        holeNumber=1; reserve=startingStrokes; spent=score=completed=streak=bestStreak=totalStrokes=0;
        running=true; holeDone=waterHit=false;
        powerController.enabled=true;
        var aim=powerController.aimPivot.GetComponent<AimController>(); if(aim!=null) aim.enabled=true;
        if(finalResultsPanel!=null) finalResultsPanel.SetActive(false);
        GenerateAndLoad();
    }
    void GenerateAndLoad()
    {
        if(proceduralCourses && generator.Ready) { generator.Generate(holeNumber); LoadHole(0); }
        else LoadHole((holeNumber-1)%holeObjects.Length);
    }
    int activeIndex;
    int lastHoleShots;
    private TMP_Text reserveText;
    private Coroutine rewardRoutine;
    void LateUpdate()
    {
        if (reserveText == null || !running || holeDone) return;
        if (reserve-spent == 1)
            reserveText.color = Color.Lerp(new Color32(255,105,85,255), new Color32(255,190,150,255), Mathf.PingPong(Time.unscaledTime*2f,1f));
    }
    IEnumerator AnimateReward(int gain, int multiplier, int restored, int strokes, int par)
    {
        float t=0f;
        while(t<0.45f)
        {
            t+=Time.unscaledDeltaTime;
            float f=Mathf.Clamp01(t/0.45f);
            SetReward(Mathf.RoundToInt(gain*f),multiplier,restored,strokes,par);
            if(streakText!=null) streakText.rectTransform.localScale=Vector3.one*(1f+0.12f*Mathf.Sin(f*Mathf.PI));
            if(reserveText!=null && restored>0) reserveText.color=Color.Lerp(Color.white,new Color32(166,217,119,255),f);
            yield return null;
        }
        SetReward(gain,multiplier,restored,strokes,par);
        if(streakText!=null) streakText.rectTransform.localScale=Vector3.one;
        UpdateUI(); rewardRoutine=null;
    }
    void SetReward(int gain,int multiplier,int restored,int strokes,int par)
    {
        if(powerController.completionMessage!=null)
            powerController.completionMessage.text="SHOTS "+strokes+" | PAR "+par+"\n<color=#F5D77B><b>+"+gain+" POINTS  x"+multiplier+"</b></color>\n<color=#A6D977>+"+restored+" STROKES RESTORED</color>";
    }
    public void SetupHUD()
    {
        if (reserveText != null || powerController == null || powerController.shotCounterText == null) return;
        TMP_Text shotsText = powerController.shotCounterText;
        var existing = shotsText.transform.parent.Find("StrokeReserveText");
        reserveText = existing != null ? existing.GetComponent<TMP_Text>() : null;
        if (reserveText == null) { reserveText = Instantiate(shotsText, shotsText.transform.parent); reserveText.name = "StrokeReserveText"; }
        TMP_Text[] fields = { holeNumberText, parText, shotsText, reserveText, totalScoreText, streakText };
        for (int i = 0; i < fields.Length; i++)
        {
            if (fields[i] == null) continue;
            RectTransform rt = fields[i].rectTransform;
            rt.anchorMin = new Vector2(i / 6f, 0f);
            rt.anchorMax = new Vector2((i + 1) / 6f, 1f);
            rt.offsetMin = new Vector2(4f, 0f);
            rt.offsetMax = new Vector2(-4f, 0f);
            rt.localScale = Vector3.one;
            fields[i].alignment = TextAlignmentOptions.Center;
            fields[i].enableAutoSizing = true;
            fields[i].fontSizeMin = 12;
            fields[i].fontSizeMax = 28;
        }
    }
    public void LoadHole(int index)
    {
        activeIndex=index; spent=0; holeDone=false; waterHit=false;
        rewardRoutine=null; if(streakText!=null) streakText.rectTransform.localScale=Vector3.one;
        StopAllCoroutines();
        if(streakFeedbackText!=null) streakFeedbackText.gameObject.SetActive(false);
        for(int i=0;i<holeObjects.Length;i++) holeObjects[i].SetActive(i==index);
        var cup=holeObjects[index].GetComponentInChildren<HoleController>(); if(cup!=null) cup.ResetHole();
        if(hudPanel!=null) hudPanel.SetActive(true);
        if(powerController.powerBar!=null) powerController.powerBar.gameObject.SetActive(true);
        powerController.PrepareForHole(holePars[index],holeStartPositions[index].position);
        UpdateUI();
    }
    public void UpdateStrokeHUD(int shots) { spent=shots; UpdateUI(); }
    void UpdateUI()
    {
        SetupHUD();
        if(holeNumberText!=null) holeNumberText.text="HOLE "+holeNumber;
        if(parText!=null) parText.text="PAR "+holePars[activeIndex];
        if(totalScoreText!=null) totalScoreText.text="SCORE "+score;
        if(streakText!=null) streakText.text="MULTIPLIER x"+Mathf.Clamp(streak,1,5);
        if(powerController.shotCounterText!=null) {
            int left=Mathf.Max(0,reserve-spent);
            int currentShots = holeDone ? lastHoleShots : spent;
            int par = holePars[activeIndex];
            powerController.shotCounterText.text="SHOTS "+currentShots;
            Color cream = new Color32(255,245,220,255);
            Color lime = new Color32(166,217,119,255);
            Color red = new Color32(255,105,85,255);
            Color gold = new Color32(245,215,123,255);
            powerController.shotCounterText.color=currentShots>par?red:currentShots==par?cream:lime;
            if(reserveText!=null) {
                reserveText.text="STROKES LEFT "+left;
                reserveText.color=left<=2?red:left<=4?gold:lime;
            }
            if(streakText!=null) streakText.color=streak>1?gold:cream;
        }
    }
    public bool CheckExhausted()
    {
        if(!running || holeDone || spent<reserve) return false;
        totalStrokes+=spent; ShowFinalResults(); return true;
    }
    public void CompleteCurrentHole(int strokes)
    {
        if(!running || holeDone) return;
        holeDone=true; lastHoleShots=strokes; completed++; totalStrokes+=strokes;
        int par=holePars[activeIndex], delta=par-strokes;
        bool clean=delta>=0&&!waterHit;
        streak=clean?streak+1:0; bestStreak=Mathf.Max(bestStreak,streak);
        int points=strokes==1?500:delta>=2?350:delta==1?250:delta==0?150:delta==-1?75:25;
        int multiplier=Mathf.Clamp(streak,1,5), gain=points*multiplier;
        SpiniPresentation.Reward(this,clean,multiplier);
        int remaining=Mathf.Max(0,reserve-strokes);
        score+=gain; reserve=Mathf.Clamp(reserve-strokes+par,0,maximumReserve); spent=0;
        int restored=Mathf.Max(0,reserve-remaining);
        UpdateUI(); ShowStreakFeedback(clean?"CLEAN RUN x"+multiplier:"STREAK BROKEN!");
        SetReward(0,multiplier,restored,strokes,par);
        rewardRoutine=StartCoroutine(AnimateReward(gain,multiplier,restored,strokes,par));
    }
    public void AdvanceToNextHole()
    {
        if(!running || !holeDone) return;
        if(reserve<=0) { ShowFinalResults(); return; }
        holeNumber++; GenerateAndLoad();
    }
    public void ResetStreak() { waterHit=true; streak=0; UpdateUI(); ShowStreakFeedback("WATER PENALTY!"); }
    void ShowFinalResults()
    {
        running=false; StopAllCoroutines();
        SpiniPresentation.GameOver(this);
        var aim=powerController.aimPivot.GetComponent<AimController>(); if(aim!=null){aim.HideAim();aim.enabled=false;}
        powerController.enabled=false;
        if(powerController.restartButton!=null) powerController.restartButton.SetActive(false);
        if(powerController.resultText!=null) powerController.resultText.gameObject.SetActive(false);
        if(powerController.completionMessage!=null) powerController.completionMessage.gameObject.SetActive(false);
        if(powerController.actionPromptText!=null) powerController.actionPromptText.gameObject.SetActive(false);
        if(powerController.powerBar!=null) powerController.powerBar.gameObject.SetActive(false);
        if(hudPanel!=null) hudPanel.SetActive(false);
        int old=PlayerPrefs.GetInt(HighScoreKey,0), high=Mathf.Max(old,score);
        PlayerPrefs.SetInt(HighScoreKey,high); PlayerPrefs.Save();
        if(finalResultsText!=null) finalResultsText.text="<size=52><b>RUN OVER!</b></size>\n"+(score>old?"<color=#F5D77B>NEW HIGH SCORE!</color>":"FINAL SCORE")+"\n<size=72><color=#A6D977>"+score+"</color></size>\n\nHOLES CLEARED: "+completed+"\nTOTAL STROKES: "+totalStrokes+"\nBEST MULTIPLIER: x"+Mathf.Clamp(bestStreak,1,5)+"\n\n<color=#F5D77B>"+"HIGH SCORE: "+high+"</color>";
        if(finalResultsPanel!=null) finalResultsPanel.SetActive(true);
    }
    public void ShowStreakFeedback(string message)
    {
        if(streakFeedbackText==null)return;
        StopAllCoroutines(); StartCoroutine(Feedback(message));
    }
    IEnumerator Feedback(string message)
    {
        streakFeedbackText.text=message; streakFeedbackText.gameObject.SetActive(true);
        float t=0; while(t<.3f){t+=Time.deltaTime;streakFeedbackText.transform.localScale=Vector3.one*(1f+.25f*Mathf.Sin(Mathf.Clamp01(t/.3f)*Mathf.PI));yield return null;}
        streakFeedbackText.transform.localScale=Vector3.one;yield return new WaitForSeconds(1.2f);streakFeedbackText.gameObject.SetActive(false);
    }
}

using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Menu")]
    public TMP_Text personalBestText;
    public GameObject mainMenuPanel;
    public GameObject holeCompletionPanel;
    public GameObject finalResultsPanel;

    [Header("Gameplay")]
    public CourseManager courseManager;
    public PowerController powerController;
    public AimController aimController;

    void Start()
    {
        mainMenuPanel.SetActive(true);
        SpiniAudio.Ensure(gameObject);
        if (personalBestText != null)
            personalBestText.text = "PERSONAL BEST: " + PlayerPrefs.GetInt("SPINI_EndlessHighScore", 0).ToString("N0");
        powerController.enabled = false;
        aimController.enabled = false;
    }

    void LateUpdate()
    {
        if (Input.anyKeyDown && mainMenuPanel.activeInHierarchy && SpiniAudio.Instance) SpiniAudio.Instance.Music(true);
        if (!Input.GetKeyDown(KeyCode.Space))
            return;

        if (mainMenuPanel.activeInHierarchy)
        {
            PlayGame();
            return;
        }

        if (finalResultsPanel.activeInHierarchy)
        {
            RestartGame();
            return;
        }

        if (holeCompletionPanel.activeInHierarchy)
        {
            NextHole();
        }
    }

    public void PlayGame()
    {
        mainMenuPanel.SetActive(false);
        SpiniAudio.Cue(a=>a.menuSelection);
        if(SpiniAudio.Instance) SpiniAudio.Instance.Music(false);

        ClearSelection();

        powerController.enabled = true;
        aimController.enabled = true;

        courseManager.RestartCourse();
    }

    public void NextHole()
    {
        ClearSelection();
        courseManager.AdvanceToNextHole();
    }

    public void RestartGame()
    {
        ClearSelection();
        courseManager.RestartCourse();
    }

    void ClearSelection()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
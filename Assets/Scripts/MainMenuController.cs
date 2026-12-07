using UnityEngine;
using UnityEngine.EventSystems;

public class MainMenuController : MonoBehaviour
{
    [Header("Menu")]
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

        powerController.enabled = false;
        aimController.enabled = false;
    }

    void LateUpdate()
    {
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
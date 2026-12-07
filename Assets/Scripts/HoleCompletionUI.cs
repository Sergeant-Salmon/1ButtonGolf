using UnityEngine;
using TMPro;

public class HoleCompletionUI : MonoBehaviour
{
    [Header("References")]
    public PowerController powerController;
    public GameObject holeCompletionPanel;
    public GameObject finalResultsPanel;

    private bool wasCompleted = false;

    void LateUpdate()
    {
        if (powerController == null ||
            holeCompletionPanel == null)
            return;

        bool showingFinalResults =
            finalResultsPanel != null &&
            finalResultsPanel.activeInHierarchy;

        bool holeCompleted =
            powerController.restartButton != null &&
            powerController.restartButton.activeSelf &&
            !showingFinalResults;

        holeCompletionPanel.SetActive(holeCompleted);

        if (powerController.powerBar != null)
        {
            powerController.powerBar.gameObject.SetActive(
                !holeCompleted && !showingFinalResults
            );
        }

        wasCompleted = holeCompleted;
    }
}
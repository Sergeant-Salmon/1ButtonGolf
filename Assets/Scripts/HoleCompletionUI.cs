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

        if (holeCompleted && !wasCompleted)
        {
            if (powerController.completionMessage != null)
            {
                string message =
                    powerController.completionMessage.text;

                message = message.Replace(
                    "HOLE COMPLETED!", ""
                ).Trim();

                message = message.Replace(
                    "Shots:", "SHOTS"
                );

                powerController.completionMessage.text =
                    "HOLE COMPLETED!\n\n" +
                    message +
                    "     |     PAR " +
                    powerController.par;
            }
        }

        wasCompleted = holeCompleted;
    }
}
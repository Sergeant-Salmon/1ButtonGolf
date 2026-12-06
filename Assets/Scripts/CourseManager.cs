
using UnityEngine;
using TMPro;

public class CourseManager : MonoBehaviour
{
    [Header("Course Objects")]
    public GameObject[] holeObjects;
    public Transform[] holeStartPositions;
    public int[] holePars;

    [Header("Ball")]
    //public Transform ball;

    [Header("Course UI")]
    public TMP_Text holeNumberText;
    public TMP_Text totalScoreText;
    public TMP_Text streakText;
    public TMP_Text streakFeedbackText;

    [Header("Final Results")]
    public GameObject finalResultsPanel;
    public TMP_Text finalResultsText;

    public PowerController powerController;

    private int currentHoleIndex = 0;
    private int totalStrokes = 0;
    private int[] holeScores;

    private int currentStreak = 0;
    private int bestStreak = 0;

    void Start()
    {
        holeScores = new int[holeObjects.Length];

        LoadHole(0);
        UpdateCourseUI();
    }

    public void LoadHole(int index)
    {
        if (index < 0 || index >= holeObjects.Length)
            return;

        currentHoleIndex = index;

        for (int i = 0; i < holeObjects.Length; i++)
        {
            holeObjects[i].SetActive(i == index);
        }

        HoleController holeController =
            holeObjects[index].GetComponentInChildren<HoleController>();

        if (holeController != null)
        {
            holeController.ResetHole();
        }

        powerController.PrepareForHole(
            holePars[index],
            holeStartPositions[index].position
        );

        UpdateCourseUI();

        Debug.Log("Loaded Hole " + (index + 1));
    }

    public void CompleteCurrentHole(int strokes)
    {
        if (holeScores[currentHoleIndex] != 0)
            return;

        holeScores[currentHoleIndex] = strokes;
        totalStrokes += strokes;

        if (strokes <= holePars[currentHoleIndex])
        {
            currentStreak++;

            if (currentStreak > bestStreak)
                bestStreak = currentStreak;

            ShowStreakFeedback("CLEAN RUN! x" + currentStreak);
        }
        else
        {
            currentStreak = 0;
            ShowStreakFeedback("STREAK BROKEN!");
        }

        UpdateCourseUI();

        Debug.Log("Hole " + (currentHoleIndex + 1) +
                  " completed in " + strokes + " strokes.");
    }

    public void AdvanceToNextHole()
    {
        if (currentHoleIndex >= holeObjects.Length - 1)
        {
            ShowFinalResults();
            return;
        }

        LoadHole(currentHoleIndex + 1);
    }

    void ShowFinalResults()
        {
            if (finalResultsPanel != null)
                finalResultsPanel.SetActive(true);

            if (finalResultsText != null)
            {
                finalResultsText.text =
                    "COURSE COMPLETED!\n\n" +
                    "TOTAL STROKES: " + totalStrokes +
                    "\n\n" +
                    "HOLE 1: " + holeScores[0] + " STROKES\n" +
                    "HOLE 2: " + holeScores[1] + " STROKES\n" +
                    "HOLE 3: " + holeScores[2] + " STROKES";

                    finalResultsText.text +=
                        "\n\nBEST CLEAN RUN: " + bestStreak;
            }

            Debug.Log("COURSE COMPLETED! Total strokes: " + totalStrokes);
        }

    void UpdateCourseUI()
    {
        if (holeNumberText != null)
        {
            holeNumberText.text =
                "HOLE " + (currentHoleIndex + 1) +
                " / " + holeObjects.Length;
        }

        if (totalScoreText != null)
        {
            totalScoreText.text = "TOTAL STROKES: " + totalStrokes;
        }

        if (streakText != null)
        {       
            streakText.text = "CLEAN RUN: " + currentStreak;
        }
    }

    public void RestartCourse()
    {
        totalStrokes = 0;
        currentStreak = 0;
        bestStreak = 0;

        for (int i = 0; i < holeScores.Length; i++)
        {
            holeScores[i] = 0;
        }

        if (finalResultsPanel != null)
            finalResultsPanel.SetActive(false);

        LoadHole(0);
        UpdateCourseUI();
    }

    public void ResetStreak()
    {
        currentStreak = 0;
        UpdateCourseUI();

        Debug.Log("Clean run streak broken!");
    }

    public void ShowStreakFeedback(string message)
    {
        if (streakFeedbackText == null)
            return;

        StopAllCoroutines();
        StartCoroutine(DisplayStreakFeedback(message));
    }

    System.Collections.IEnumerator DisplayStreakFeedback(string message)
    {
        Transform feedbackTransform = streakFeedbackText.transform;

        streakFeedbackText.gameObject.SetActive(true);
        streakFeedbackText.text = message;

        feedbackTransform.localScale = Vector3.one * 0.5f;

        float duration = 0.2f;
        float elapsed = 0f;

        // Pop into view.
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = elapsed / duration;

            feedbackTransform.localScale = Vector3.Lerp(
                Vector3.one * 0.5f,
                Vector3.one * 1.2f,
                progress
            );

            yield return null;
        }

        // Settle back to normal size.
        elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = elapsed / duration;

            feedbackTransform.localScale = Vector3.Lerp(
                Vector3.one * 1.2f,
                Vector3.one,
                progress
            );

            yield return null;
        }

        feedbackTransform.localScale = Vector3.one;

        yield return new WaitForSeconds(1.2f);

        streakFeedbackText.gameObject.SetActive(false);
    }
}

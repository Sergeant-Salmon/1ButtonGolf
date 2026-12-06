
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

    [Header("Final Results")]
    public GameObject finalResultsPanel;
    public TMP_Text finalResultsText;

    public PowerController powerController;

    private int currentHoleIndex = 0;
    private int totalStrokes = 0;
    private int[] holeScores;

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
    }

    public void RestartCourse()
    {
        totalStrokes = 0;

        for (int i = 0; i < holeScores.Length; i++)
        {
            holeScores[i] = 0;
        }

        if (finalResultsPanel != null)
            finalResultsPanel.SetActive(false);

        LoadHole(0);
        UpdateCourseUI();
    }
}

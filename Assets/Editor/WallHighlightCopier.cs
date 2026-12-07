using UnityEngine;
using UnityEditor;

public class WallHighlightCopier : EditorWindow
{
    private GameObject sourceWall;
    private float highlightThickness = 0.25f;

    [MenuItem("Tools/Copy Wall Highlights")]
    public static void OpenWindow()
    {
        GetWindow<WallHighlightCopier>("Wall Highlights");
    }

    void OnGUI()
    {
        GUILayout.Label(
            "Wall Highlight Tool",
            EditorStyles.boldLabel
        );

        sourceWall = (GameObject)EditorGUILayout.ObjectField(
            "Source Wall",
            sourceWall,
            typeof(GameObject),
            true
        );

        highlightThickness = EditorGUILayout.Slider(
            "Highlight Thickness",
            highlightThickness,
            0.05f,
            0.5f
        );

        GUILayout.Space(10);

        if (GUILayout.Button("Apply / Fix Highlights"))
        {
            ApplyHighlights();
        }
    }

    void ApplyHighlights()
    {
        if (sourceWall == null)
        {
            Debug.LogWarning("Assign a source wall.");
            return;
        }

        Transform sourceHighlight =
            sourceWall.transform.Find("Highlight");

        if (sourceHighlight == null)
        {
            Debug.LogWarning("Source wall needs a Highlight child.");
            return;
        }

        Vector2 lightDirection =
            new Vector2(-1f, 1f).normalized;

        int count = 0;

        foreach (GameObject wall in Selection.gameObjects)
        {
            SpriteRenderer wallRenderer =
                wall.GetComponent<SpriteRenderer>();

            if (wallRenderer == null)
                continue;

            Transform highlight =
                wall.transform.Find("Highlight");

            if (highlight == null)
            {
                GameObject newHighlight = Instantiate(
                    sourceHighlight.gameObject,
                    wall.transform,
                    false
                );

                newHighlight.name = "Highlight";
                highlight = newHighlight.transform;

                Undo.RegisterCreatedObjectUndo(
                    newHighlight,
                    "Create Wall Highlight"
                );
            }

            Undo.RecordObject(
                highlight,
                "Fix Wall Highlight"
            );

            Vector3 worldX =
                wall.transform.TransformVector(Vector3.right);

            Vector3 worldY =
                wall.transform.TransformVector(Vector3.up);

            bool horizontalLocal =
                worldX.magnitude >= worldY.magnitude;

            highlight.localRotation = Quaternion.identity;

            float offset =
                (1f - highlightThickness) / 2f;

            if (horizontalLocal)
            {
                float side = Vector2.Dot(
                    (Vector2)worldY.normalized,
                    lightDirection
                ) >= -0.0001f ? 1f : -1f;

                highlight.localScale = new Vector3(
                    1f,
                    highlightThickness,
                    1f
                );

                highlight.localPosition = new Vector3(
                    0f,
                    offset * side,
                    0f
                );
            }
            else
            {
                float side = Vector2.Dot(
                    (Vector2)worldX.normalized,
                    lightDirection
                ) >= -0.0001f ? 1f : -1f;

                highlight.localScale = new Vector3(
                    highlightThickness,
                    1f,
                    1f
                );

                highlight.localPosition = new Vector3(
                    offset * side,
                    0f,
                    0f
                );
            }

            SpriteRenderer highlightRenderer =
                highlight.GetComponent<SpriteRenderer>();

            if (highlightRenderer != null)
            {
                Undo.RecordObject(
                    highlightRenderer,
                    "Update Highlight Renderer"
                );

                highlightRenderer.color =
                    new Color32(70, 107, 84, 255);

                highlightRenderer.sortingLayerID =
                    wallRenderer.sortingLayerID;

                highlightRenderer.sortingOrder =
                    wallRenderer.sortingOrder + 1;
            }

            Undo.RecordObject(
                wallRenderer,
                "Update Wall Colour"
            );

            wallRenderer.color =
                new Color32(38, 61, 53, 255);

            count++;
        }

        Debug.Log("Updated " + count + " wall highlights.");
    }
}
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WGGraphDisplay : MonoBehaviour
{
    public GameObject dotPrefab; // Assign a dot prefab in the inspector
    public Transform parentPanel; // Assign a parent container in the inspector
    public float xSpacing = 50f; // Space between dots on the X-axis
    public float ySpacing = 50f; // Space for numbers (0 to 9)
    public Vector2 startPosition; //= new Vector2(-440f, -262.5f);

    public GameObject linePrefab;
    private List<GameObject> dots = new List<GameObject>();


    private void OnEnable()
    {
        //int[] numbers = { 0, 5, 6, 3, 2 };
        //DisplayNumbers(numbers);
    }

    public void DisplayNumbers(int[] numbers)
    {
        // Clear previous dots
        for (int i = 5; i < parentPanel.childCount; i++)
        {
            Destroy(parentPanel.GetChild(i).gameObject);
        }
        //foreach (Transform child in parentPanel)
        //{
        //    Destroy(child.gameObject);
        //}

        // Loop through the numbers and create dots
        dots.Clear();
        for (int i = 0; i < numbers.Length; i++)
        {
            int number = numbers[i];
            GameObject dot = Instantiate(dotPrefab, parentPanel);

            // Calculate dot position
            RectTransform rectTransform = dot.GetComponent<RectTransform>();
            float xPos = i * xSpacing+ (startPosition.x);
            float yPos = number * ySpacing +(startPosition.y);
            rectTransform.anchoredPosition = new Vector2(xPos, yPos);

            // Add to list for line drawing
            dots.Add(dot);

            // Customize dot appearance (optional)
            dot.GetComponent<Image>().color = GetColorForNumber(i);
        }

        // Draw lines between dots
        DrawLines();
    }
    private void DrawLines()
    {
        for (int i = 0; i < dots.Count - 1; i++)
        {
            // Get positions of two dots
            RectTransform dot1 = dots[i].GetComponent<RectTransform>();
            RectTransform dot2 = dots[i + 1].GetComponent<RectTransform>();

            // Create a line
            GameObject line = Instantiate(linePrefab, parentPanel);

            // Set the position and size of the line
            RectTransform lineRect = line.GetComponent<RectTransform>();
            Vector2 startPosition = dot1.anchoredPosition;
            Vector2 endPosition = dot2.anchoredPosition;
            Vector2 direction = endPosition - startPosition;

            // Set line position and size
            lineRect.anchoredPosition = startPosition + direction / 2f; // Midpoint
            lineRect.sizeDelta = new Vector2(direction.magnitude, 2f); // Width and thickness
            lineRect.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg); // Rotation
        }
    }
    private Color GetColorForNumber(int index)
    {
        // Alternate colors or use logic for specific colors
        if (index % 3 == 0) return Color.green;
        if (index % 3 == 1) return Color.red;
        return Color.black;
    }
}

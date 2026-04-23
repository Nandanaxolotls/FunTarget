using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DrawPath : MonoBehaviour
{
    public Transform startPoint; // Initial position of the object
    public float initialVelocity = 10f; // Initial velocity of the object
    public float angle = 45f; // Launch angle in degrees
    public int numberOfPoints = 100; // Number of points to calculate and draw the trajectory
    public float timeBetweenPoints = 0.05f; // Time interval between trajectory points

    public GameObject trajectoryPointPrefab; // Prefab for the trajectory points
    private GameObject[] trajectoryPoints; // Array to store trajectory points

    private void Start()
    {
        trajectoryPoints = new GameObject[numberOfPoints];

        for (int i = 0; i < numberOfPoints; i++)
        {
            trajectoryPoints[i] = Instantiate(trajectoryPointPrefab, Vector3.zero, Quaternion.identity);
        }
    }

    private void Update()
    {
        float angleInRadians = angle * Mathf.Deg2Rad;
        Vector2 launchDirection = new Vector2(Mathf.Cos(angleInRadians), Mathf.Sin(angleInRadians)).normalized;
        Vector2 currentPosition = startPoint.position;

        for (int i = 0; i < numberOfPoints; i++)
        {
            float time = i * timeBetweenPoints;
            float x = currentPosition.x + launchDirection.x * initialVelocity * time;
            float y = currentPosition.y + launchDirection.y * initialVelocity * time - 0.5f * Physics2D.gravity.magnitude * time * time;
            trajectoryPoints[i].transform.position = new Vector2(x, y);

            // Scale the trajectory points based on their index
            float scaleValue = Mathf.Pow(0.8f, i); // You can adjust the scale factor as needed
            trajectoryPoints[i].transform.localScale = new Vector3(scaleValue, scaleValue, 1f);
        }
    }
}

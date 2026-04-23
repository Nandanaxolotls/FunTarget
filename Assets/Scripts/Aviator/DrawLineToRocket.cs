using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DrawLineToRocket : MonoBehaviour
{
    //public RectTransform rocketRectTransform; // Reference to the RectTransform of the rocket
    //public Vector3 startingPosition; // Starting position for the line

    //private RectTransform myRectTransform;
    //private Image myImage;

    //void Start()
    //{
    //    myRectTransform = GetComponent<RectTransform>();
    //    myImage = GetComponent<Image>();
    //}

    //void Update()
    //{
    //    if (rocketRectTransform != null && myRectTransform != null)
    //    {
    //        Vector3[] corners = new Vector3[4];
    //        myRectTransform.GetWorldCorners(corners);

    //        Vector3 startPos = RectTransformUtility.WorldToScreenPoint(Camera.main, corners[0] + startingPosition);
    //        Vector3 endPos = RectTransformUtility.WorldToScreenPoint(Camera.main, rocketRectTransform.position);

    //        DrawLine(startPos, endPos);
    //    }
    //}

    //private void DrawLine(Vector3 start, Vector3 end)
    //{
    //    myImage.enabled = true;

    //    Vector2 dir = (end - start).normalized;
    //    float distance = Vector3.Distance(start, end);

    //    myRectTransform.sizeDelta = new Vector2(distance, myRectTransform.sizeDelta.y);
    //    myRectTransform.position = new Vector3(start.x, start.y) + dir * distance * 0.5f;
    //    myRectTransform.rotation = Quaternion.LookRotation(Vector3.forward, dir);
    //}
}

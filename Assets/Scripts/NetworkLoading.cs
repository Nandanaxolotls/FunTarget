using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class NetworkLoading : MonoBehaviour
{
    public float rotationDuration = 1f;
    public float rotationAngle = 360f;
    public GameObject img;

    void OnEnable()
    {
        // Start the rotation loop
        RotateLoop();
    }

    void RotateLoop()
    {
        // Rotate the image on the Z-axis continuously
        img.GetComponent<RectTransform>().DORotate(new Vector3(0, 0, rotationAngle), rotationDuration)
            .SetEase(Ease.Linear)// Use linear easing for constant speed
            .OnComplete(() => {
                img.GetComponent<RectTransform>().localRotation=Quaternion.Euler(0, 0, 0);
                RotateLoop(); });// Loop indefinitely
    }
}

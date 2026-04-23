using DG.Tweening;
using UnityEngine;

public class PopupAnimtion : MonoBehaviour
{
    public RectTransform imageRectTransform;
    public Vector3 targetScale = new Vector3(1, 1, 1);
    public float animationDuration = 1f;

    // Call this method when the popup opens
    private void OnEnable()
    {
        OpenPopup();
    }
    public void OpenPopup()
    {
        // Ensure the imageRectTransform is not null
        if (imageRectTransform != null)
        {
            // Set the initial scale to zero
            imageRectTransform.localScale = Vector3.zero;

            // Use DOTween to animate the scale to the target scale
            imageRectTransform.DOScale(targetScale, animationDuration)
                .SetEase(Ease.OutBack); // You can change the easing function as needed
        }
        else
        {
            Debug.LogError("Image RectTransform is not assigned.");
        }
    }
}

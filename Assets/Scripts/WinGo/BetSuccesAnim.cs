using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BetSuccesAnim : MonoBehaviour
{
    public Image targetImage;

    void OnEnable()
    {
        if (targetImage != null)
        {
            // Set the initial scale to zero on the x-axis, leaving y and z as is
            targetImage.rectTransform.localScale = new Vector3(0, 1, 1);

            // Animate the x-axis scale from 0 to 1 over 0.5 seconds
            targetImage.rectTransform.DOScaleX(1, 0.5f).SetEase(Ease.OutBack).OnComplete(() => { Invoke(nameof(Hide), 1f); });
        }
        else
        {
            Debug.LogWarning("Target Image is not assigned.");
        }
    }

    void Hide()
    {
        gameObject.SetActive(false);
    }
}

using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CardWithDraw : MonoBehaviour
{
    [System.Serializable]
    public class AnimationCompleteEvent : UnityEvent { }

    public AnimationCompleteEvent onAnimationComplete;
    public RectTransform cardRectTransform;

    void Start()
    {
        cardRectTransform = GetComponent<RectTransform>();

        // Call your custom function to start the animation
        //StartCardAnimation();
    }

   [ContextMenu("Do Animation")]
    public void StartCardAnimation()
    {
        // Start with the initial scale of 1
        cardRectTransform.localScale = Vector3.one;

        // Tween to scale up to 1.2
        cardRectTransform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f)
            .SetEase(Ease.OutSine) // Use a suitable easing function
            .OnComplete(() =>
            {
                // Tween to scale X to 0
                cardRectTransform.DOScaleX(0f, 0.1f)
                    .SetEase(Ease.InQuad) // Use a suitable easing function
                    .SetDelay(0.15f)
                    .OnComplete(() =>
                    {
                        onAnimationComplete?.Invoke();
                        SoundManager.instance.PlayCardFlipSound();
                        // Tween to scale X back to 1.2
                        cardRectTransform.DOScaleX(1.2f, 0.1f)
                            .SetEase(Ease.OutQuad)
                            .OnComplete(()=>
                            {
                                cardRectTransform.DOScale(new Vector3(1f, 1f, 1f), 0.2f)
           .SetEase(Ease.InOutSine);
                            }
                            ); // Use a suitable easing function
                    });
            });

           
    }
}

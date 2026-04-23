using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RandomSelectionManager : MonoBehaviour
{
    public BetPopupSetting betpopupSetting;
    public List<Image> numberImages; // Assign 0-9 images here in the Inspector
    public Button randomButton; // The button to start the animation

    private void Start()
    {
        randomButton.onClick.AddListener(StartRandomAnimation);
    }

    private void StartRandomAnimation()
    {
        StartCoroutine(RandomAnimateImages());
    }

    private IEnumerator RandomAnimateImages()
    {
        float animationDuration = 3f;
        float elapsedTime = 0f;
        float scaleUpDuration = 0.1f;
        float scaleDownDuration = 0.1f;

        // Animate random images for 3 seconds
        while (elapsedTime < animationDuration)
        {
            int randomIndex = Random.Range(0, numberImages.Count);
            Image randomImage = numberImages[randomIndex];

            // Scale up
            randomImage.rectTransform.DOScale(2f, scaleUpDuration).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(scaleUpDuration);

            // Scale down
            randomImage.rectTransform.DOScale(1.8f, scaleDownDuration).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(scaleDownDuration);

            elapsedTime += scaleUpDuration + scaleDownDuration;
        }


        int ran=Random.Range(0, numberImages.Count);

        betpopupSetting.OpenWithId(ran);
        betpopupSetting.gameObject.SetActive(true);

        // Scale up the final chosen image to indicate selection
        //selectedImage.rectTransform.DOScale(1.8f, 0.3f).SetEase(Ease.OutBack).OnComplete(() =>
        //{
        //    selectedImage.rectTransform.DOScale(1.8f, 0.3f).SetEase(Ease.InBack);
        //});
    }
}

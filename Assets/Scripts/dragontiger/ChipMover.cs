using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.Events;

public class ChipMover : MonoBehaviour
{
    public BetManager betManager;
    public Image[] chipsImagePrefab;
    public Image[] targetCardImage;
    public Image chipStartPonits;
    [SerializeField] int[] chipValues;

    public int numberOfImagesToSpawn = 10;
    public float duration;
    Vector2 target;
    public Ease ease = Ease.Flash;
    public Ease ease2 = Ease.Flash;
    public float timeToPlayprofileAnim;
    public float moveF;
    public float moveB;
    public UnityEvent oncompleteImageAnim;
    public bool BundleBet;

    public void StartMove()
    {
        chipStartPonits.rectTransform.DOAnchorPosX(moveF, timeToPlayprofileAnim).SetEase(ease2)
            .OnComplete(() =>
            {
                MoveBack();
                PlayChipAnimation();
                SoundManager.instance.PlayChipBettingSound();
            });
    }

    void MoveBack()
    {
        chipStartPonits.rectTransform.DOAnchorPosX(moveB, timeToPlayprofileAnim).SetEase(ease2);
    }

    [ContextMenu("Play Animation")]

    public void PlayChipAnimation()
    {
        int chipIndex;
        int targetIndex = Random.Range(0, targetCardImage.Length);
        target = GetRandomPointInRect(targetCardImage[targetIndex].rectTransform);
        // float chipspeed = 1f;

        if (targetIndex == 1)
        {
            if (Random.value < 0.9f) return;
            chipIndex = Random.Range(0, 3);
        }
        else
        {
            chipIndex = Random.Range(0, chipsImagePrefab.Length);
        }

        Image newPlayerImage = Instantiate(chipsImagePrefab[chipIndex], targetCardImage[targetIndex].transform);
        newPlayerImage.rectTransform.position = chipStartPonits.rectTransform.position;

        MovePlayerImageToTarget(newPlayerImage, targetIndex, chipIndex); // Pass chipId as chipIndex
    }


    void MovePlayerImageToTarget(Image image, int id, int chipId)
    {
        int amount = Random.Range(200, 800);
        if (id == 1) amount = chipValues[chipId];

        // Move the image to the target position using DoTween
        image.rectTransform.DOMove(target, duration)
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                betManager.UpdateBetTextAmounts(id, amount); // Update betTextAmount with chipId
                // if (DTcontroller.betStart) betManager.PlaceDummyBet();
            });
    }

    // Get a random point within the bounds of a RectTransform
    Vector2 GetRandomPointInRect(RectTransform rectTransform)
    {
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);

        Vector2 min = new Vector2(corners[0].x, corners[0].y);
        Vector2 max = new Vector2(corners[2].x, corners[2].y);

        // Generate random point within the bounds, clamped to the rectTransform boundaries
        float randomX = Mathf.Clamp(Random.Range(min.x, max.x), min.x, max.x);
        float randomY = Mathf.Clamp(Random.Range(min.y, max.y), min.y, max.y);

        return new Vector2(randomX, randomY);
    }

    private float time;
    public float interval;

    private void Update()
    {
        if (!DTcontroller.betStart) return;
        time -= Time.deltaTime;
        if (time <= 0)
        {
            if (BundleBet) PlayBundleChipAnimation();
            time = interval;
        }
    }

    #region bundlebet
    public void PlayBundleChipAnimation()
    {
        float[] chipWeights = { 0.3f, 0.2f, 0.1f, 0.1f, 0.1f, 0.1f };
        int chipIndex = WeightedRandomIndex(chipWeights);
        int t = Random.Range(0, targetCardImage.Length);

        if (t == 1)
        {
            if (Random.value < 0.9f) return;
            chipIndex = Random.Range(0, 3);
        }
        target = GetRandomPointInRect(targetCardImage[t].rectTransform);
        Image newPlayerImage = Instantiate(chipsImagePrefab[chipIndex], targetCardImage[t].transform);
        newPlayerImage.rectTransform.position = chipStartPonits.rectTransform.position;
        MoveBundlePlayerImageToTarget(newPlayerImage, t, chipIndex); // Pass chipId as chipIndex

        // if (BundleBet) StartMove();
    }

    // Function to perform weighted random selection
    private int WeightedRandomIndex(float[] weights)
    {
        float totalWeight = 0;
        foreach (float weight in weights)
        {
            totalWeight += weight;
        }

        float randomValue = Random.value * totalWeight;

        for (int i = 0; i < weights.Length; i++)
        {
            if (randomValue < weights[i]) return i;
            randomValue -= weights[i];
        }

        // This should never happen if the sum of weights equals 1
        return weights.Length - 1;
    }

    void MoveBundlePlayerImageToTarget(Image image, int cardId, int chipId)
    {
        int amount = 0;
        if (Random.value <= 0.5f)
        {
            amount = Random.Range(20, 50);
        }
        else if (Random.value <= 0.7f)
        {
            amount = Random.Range(50, 100);

        }
        else
        {
            amount = Random.Range(200, 800);
        }

        //int amount = Random.Range(200, 800);
        if (cardId == 1) amount = chipValues[chipId];

        // Move the image to the target position using DoTween
        image.rectTransform.DOMove(target, duration)
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                betManager.UpdateBetTextAmounts(cardId, amount); // Update betTextAmount with chipId
                oncompleteImageAnim?.Invoke();
                SoundManager.instance.PlayChipBettingSound();
            });

        // Destroy the image after reaching the target
    }
    #endregion
}
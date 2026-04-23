using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Car_FriendsChips : MonoBehaviour
{
    [Header("for winner Move")]
    public Car_FriendsChips friendsChips;
    public bool useForWinner;

    public bool forDummy;
    public bool sendToSpecificTargetFromMeter;
    public CarRoulleteGame carRoulleteGame;

    public Car_BetManager car_betManager;
    public Image[] chipsImagePrefab;
    public Image[] targetCardImage;
    public Image chipStartPoints;
    [SerializeField] int[] chipValues;

    public int numberOfImagesToSpawn = 10;
    public float duration;
    Vector2 target;
    public Ease ease = Ease.Flash;
    public Ease ease2 = Ease.Flash;
    public float timeToPlayProfileAnim;
    public float moveF;
    public float moveB;
    public UnityEvent onCompleteImageAnim;
    public bool BundleBet;
    public float spawnInterval = 0.1f; // Time interval between spawning chips

    private void OnEnable()
    {
        if(forDummy)
        time = 0f;
    }
    public void DestroyAllChips()
    {
        for (int i = 0; i < targetCardImage.Length; i++)
        {
            for (int j = 0; j < targetCardImage[i].transform.childCount; j++)
            {
                Destroy(targetCardImage[i].transform.GetChild(j).gameObject);
            }
        }
    }
    public void DestroyNonWinnerCarChips(int winner)
    {
        for (int i = 0; i < targetCardImage.Length; i++)
        {
            if (i == winner) continue;
            for (int j = 0; j < targetCardImage[i].transform.childCount; j++)
            {
                Destroy(targetCardImage[i].transform.GetChild(j).gameObject);
            }
        }
    }


    //public void StartMove()
    //{
    //    chipStartPoints.rectTransform.DOAnchorPosX(moveF, timeToPlayProfileAnim).SetEase(ease2)
    //        .OnComplete(() =>
    //        {
    //            MoveBack();
    //            PlayBundleChipAnimation();

    //            // PlayChipAnimation();
    //            SoundManager.instance.PlayChipBettingSound();
    //        });
    //}

    //void MoveBack()
    //{
    //    chipStartPoints.rectTransform.DOAnchorPosX(moveB, timeToPlayProfileAnim).SetEase(ease2);
    //}

    [ContextMenu("Play Animation")]
    public void PlayBundleChipAnimation()
    {
        StartCoroutine(SpawnChips());
    }

    private IEnumerator SpawnChips()
    {
        for (int i = 0; i < numberOfImagesToSpawn; i++)
        {
            float[] chipWeights = { 0.3f, 0.2f, 0.1f, 0.1f, 0.1f, 0.1f };
            int chipIndex = WeightedRandomIndex(chipWeights);
            int t = Random.Range(0, targetCardImage.Length);

            if (sendToSpecificTargetFromMeter)
            {
                t = FindObjectOfType<CarRoulletManager>().winner;
            }

            //if (useForWinner)
            //{
            //    chipStartPoints.rectTransform.position= friendsChips.targetCardImage[FindObjectOfType<CarRoulletManager>().winner].rectTransform.position;
            //}

            //if (t == 1)
            //{
            //    if (Random.value < 0.9f) continue;
            //    chipIndex = Random.Range(0, 3);
            //}
            target = GetRandomPointInRect(targetCardImage[t].rectTransform);
            Image newPlayerImage = Instantiate(chipsImagePrefab[chipIndex], targetCardImage[t].transform);
            newPlayerImage.rectTransform.position = chipStartPoints.rectTransform.position;
            MoveBundlePlayerImageToTarget(newPlayerImage, t, chipIndex); // Pass chipId as chipIndex

            yield return new WaitForSeconds(spawnInterval); // Wait before spawning the next chip
        }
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
        int amount = Random.Range(200, 800);

       // Debug.Log("move--- ");
        //if (cardId == 1) amount = chipValues[chipId];

        // Move the image to the target position using DoTween
        image.rectTransform.DOMove(target, duration)
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
              //  Debug.Log("move 2222--- ");
                if(!forDummy)
                car_betManager.UpdateBetAmountFriends(amount,cardId); // Update betTextAmount with chipId
                onCompleteImageAnim?.Invoke();

                if (forDummy)
                {
                    Destroy(image.gameObject);
                }
               // SoundManager.instance.PlayChipBettingSound();
            });

        // Optionally add visual effects like scaling or fading
        image.DOFade(1f, duration);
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
        if (forDummy)
        {
            ///
        }
        else if (!carRoulleteGame.isBettingPhase)
            return;

        time -= Time.deltaTime;
        if (time <= 0)
        {
            if (BundleBet)
            {
                PlayBundleChipAnimation();
                if(SoundManager.instance)
                SoundManager.instance.PlayChipBettingSound();
            }
            time = interval;
            //if (BundleBet)
            ////{
            ////    PlayBundleChipAnimation();
            ////    //SoundManager.instance.PlayChipBettingSound();

            ////}
            //time = interval;
        }
    }
}

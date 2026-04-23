using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarRoulletManager : MonoBehaviour
{
    public GameObject[] carLogos; // Array of car logos (each has a yellow circle with CanvasGroup).
    public float initialSpeed = 0.1f; // Initial speed of movement.
    public float fadeDuration = 0.5f; // Time for fade-out effect.
    public int stopIndex = 0; // The index of the logo to stop on.
    public int winner = -1; // The index of Winner.

    private float currentSpeed;
    private bool isSpinning;
    private float remainingResultTime; // Remaining time in the result phase.
    private int lastStoppedIndex = 0; // The last index the animation stopped at.

    public GameObject[] winTextAnim;

    void OnEnable()
    {
        currentSpeed = initialSpeed;
        isSpinning = false;

        // Ensure all circles are hidden at the start.
        foreach (GameObject logo in carLogos)
        {
            CanvasGroup circle = logo.transform.Find("yellowCircle").GetComponent<CanvasGroup>();
            circle.alpha = 0;
        }
    }

    public void StartRouletteByCarID(string carID, float resultPhaseTime)
    {
        winner = int.Parse(carID);
        List<int> matchingIndices = new List<int>();

        // Find all indices where the car ID matches
        for (int i = 0; i < carLogos.Length; i++)
        {
            if (carLogos[i].GetComponent<CarIdSetting>().CarId.ToString() == carID) // Assuming car ID is stored in the GameObject name
            {
                matchingIndices.Add(i);
            }
        }

        if (matchingIndices.Count > 0)
        {
            // Pick a random index from the matching ones
            int randomIndex = matchingIndices[Random.Range(0, matchingIndices.Count)];
            StartRoulette(randomIndex, resultPhaseTime);
        }
        else
        {
            Debug.LogError("No matching car ID found: " + carID);
        }
    }

    public void StartRoulette(int targetIndex, float resultPhaseTime)
    {
        if (!isSpinning)
        {
            stopIndex = targetIndex % carLogos.Length; // Ensure index wraps around.
            remainingResultTime = resultPhaseTime; // Set the remaining time for the result phase.

            //if (remainingResultTime < 3f)
            //{
            //    // If time is less than 3 seconds, directly show the target index.
            //    DirectShowTargetIndex();
            //}
            //else
            //{
            //    // Otherwise, start the animation.
                StartCoroutine(SpinRoulette());
            //}
        }
    }

    private void DirectShowTargetIndex()
    {
        // Hide all circles.
        foreach (GameObject logo in carLogos)
        {
            CanvasGroup circle = logo.transform.Find("yellowCircle").GetComponent<CanvasGroup>();
            circle.alpha = 0;
        }

        // Show the yellow circle on the target index.
        CanvasGroup targetCircle = carLogos[stopIndex].transform.Find("yellowCircle").GetComponent<CanvasGroup>();
        targetCircle.alpha = 1;

        // Update the last stopped index.
        lastStoppedIndex = stopIndex;
    }

    private IEnumerator SpinRoulette()
    {
        isSpinning = true;

        int currentIndex = lastStoppedIndex; // Start from the last stopped index.
        int totalLaps = 5; // Number of full laps before stopping.
        int totalSteps = totalLaps * carLogos.Length + stopIndex; // Total steps to reach target.

        // Calculate the total time required for the animation.
        float totalAnimationTime = totalSteps * currentSpeed;

        // Adjust the speed if the animation time exceeds the remaining result time.
        if (totalAnimationTime > remainingResultTime)
        {
            currentSpeed = remainingResultTime / totalSteps; // Adjust speed to fit within the remaining time.
        }

        // Array to store the last three indices for fading.
        int[] trailIndices = new int[3] { -1, -1, -1 };

        while (currentIndex < totalSteps)
        {
            // Activate the current yellow circle.
            CanvasGroup currentCircle = carLogos[currentIndex % carLogos.Length]
                .transform.Find("yellowCircle")
                .GetComponent<CanvasGroup>();
            currentCircle.alpha = 1;

            // Add the current index to the trail and fade out the previous ones.
            UpdateTrail(trailIndices, currentIndex % carLogos.Length);
            StartCoroutine(FadeTrail(trailIndices));

            // Gradually slow down near the end.
            if (currentIndex > totalSteps - carLogos.Length)
            {
                currentSpeed += 0.01f; // Increase delay for slowing effect.
            }

            currentIndex++;
            yield return new WaitForSeconds(currentSpeed);
        }

        // Ensure the circle stops exactly at the target index.
        for (int i = 0; i < carLogos.Length; i++)
        {
            CanvasGroup circle = carLogos[i].transform.Find("yellowCircle").GetComponent<CanvasGroup>();
            circle.alpha = (i == stopIndex) ? 1 : 0;
        }

        // Update the last stopped index.
        lastStoppedIndex = stopIndex;
        currentSpeed = initialSpeed;
        isSpinning = false;
        SHowWinTxt();
    }

    private void UpdateTrail(int[] trailIndices, int currentIndex)
    {
        // Shift the trail indices to store the last three active indices.
        trailIndices[2] = trailIndices[1];
        trailIndices[1] = trailIndices[0];
        trailIndices[0] = currentIndex;
    }

    private IEnumerator FadeTrail(int[] trailIndices)
    {
        // Fade out the older indices in the trail.
        for (int i = 1; i < trailIndices.Length; i++)
        {
            if (trailIndices[i] >= 0)
            {
                CanvasGroup circle = carLogos[trailIndices[i]].transform.Find("yellowCircle").GetComponent<CanvasGroup>();
                float elapsed = 0;

                while (elapsed < fadeDuration)
                {
                    elapsed += Time.deltaTime;
                    circle.alpha = Mathf.Lerp(1, 0, elapsed / fadeDuration);
                    yield return null;
                }

                circle.alpha = 0;
            }
        }
    }

    public void SHowWinTxt()
    {
        

        Debug.Log("TestWin "+winner);
        if(winner>7)
        {
            winner=Mathf.Min(0, 7);
        }
        for (int i = 0; i < winTextAnim.Length; i++)
        {
            winTextAnim[i].SetActive(i==winner);
        }

        FindObjectOfType<Car_BetManager>().MoveChipToCarMetter(winner);
        //friendsChips.DestroyAllChips();
        FindObjectOfType<Car_HistoryManager>().GetResults();

    }

    public void HideANimText()
    {
        for (int i = 0; i < winTextAnim.Length; i++)
        {
            winTextAnim[i].SetActive(false);
        }
    }

    

}

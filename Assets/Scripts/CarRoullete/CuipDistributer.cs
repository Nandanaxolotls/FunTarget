using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CuipDistributer : MonoBehaviour
{
    public Car_FriendsChips friendsChips;
    public GameObject chipPrefab;  // Assign chip bundle prefab
    public Transform tableCenter;  // Set the starting position (e.g., center of the table)

    public Transform[] winnerPositions; // All possible winners
    public Transform staticWinner; // Static winner (must be included)
    public Transform playerPosition; // Player's UI position
    public bool playerWinner = false; // Player inclusion flag
    public int chipsToSend = 3; // Number of chip bundles per player

    public void SendChipsToWinners()
    {
            tableCenter.transform.position = friendsChips.targetCardImage[FindObjectOfType<CarRoulletManager>().winner].rectTransform.position;

        StartCoroutine(DistributeChips());
    }

    IEnumerator DistributeChips()
    {
        List<Transform> availableWinners = new List<Transform>(winnerPositions);
        List<Transform> selectedWinners = new List<Transform>();

        // Ensure static winner is always included
        selectedWinners.Add(staticWinner);

        // Include player if playerWinner is true
        if (playerWinner && !selectedWinners.Contains(playerPosition))
        {
            selectedWinners.Add(playerPosition);
        }

        // Remove already selected winners from the available list
        availableWinners.Remove(staticWinner);
        availableWinners.Remove(playerPosition);

        // Randomly select remaining winners until we have exactly 4 winners
        while (selectedWinners.Count < 4 && availableWinners.Count > 0)
        {
            Transform randomWinner = availableWinners[Random.Range(0, availableWinners.Count)];
            selectedWinners.Add(randomWinner);
            availableWinners.Remove(randomWinner);
        }

        // Start distributing chips
        foreach (Transform winner in selectedWinners)
        {
            for (int i = 0; i < chipsToSend; i++)
            {
                GameObject chip = Instantiate(chipPrefab, tableCenter.position, Quaternion.identity, transform);
                chip.transform.SetAsLastSibling(); // Ensure it's rendered above other UI elements

                // Animate chip movement
                chip.transform.DOMove(winner.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() => Destroy(chip));

                yield return new WaitForSeconds(0.1f); // Delay between each chip movement
            }
        }

        // Wait for 2 seconds before activating child elements
        yield return new WaitForSeconds(1f);

        foreach (Transform winner in selectedWinners)
        {
            // Static winner's child should NOT be activated
            if (winner == staticWinner) continue;

            // Get the first child of the winner
            Transform winnerChild = winner.childCount > 0 ? winner.GetChild(0) : null;
            if (winnerChild != null)
            {
                if (winner == playerPosition && !playerWinner) continue; // Player's child should activate only if playerWinner == true

                winnerChild.gameObject.SetActive(true);
            }
        }

        yield return new WaitForSeconds(2f);
        foreach (Transform winner in selectedWinners)
        {

            // Get the first child of the winner
            Transform winnerChild = winner.childCount > 0 ? winner.GetChild(0) : null;
            if (winnerChild != null)
            {
                winnerChild.gameObject.SetActive(false);
            }
        }
    }



    //public Car_FriendsChips friendsChips;
    //public GameObject chipPrefab;  // Assign chip bundle prefab
    //public Transform tableCenter;  // Set the starting position (e.g., center of the table)

    //public Transform[] winnerPositions; // Set positions of all possible winners
    //public Transform staticWinner; // This winner is always included
    //public Transform playerPosition; // Player's UI position
    //public bool playerWinner = false; // Player inclusion flag
    //public int chipsToSend = 3; // Number of chip bundles per player

    //private void OnEnable()
    //{
    //    //SendChipsToWinners();
    //}

    //public void SendChipsToWinners()
    //{
    //    tableCenter.transform.position = friendsChips.targetCardImage[FindObjectOfType<CarRoulletManager>().winner].rectTransform.position;

    //    StartCoroutine(DistributeChips());
    //}

    //IEnumerator DistributeChips()
    //{
    //    List<Transform> availableWinners = new List<Transform>(winnerPositions);

    //    // Ensure static winner is always included
    //    List<Transform> selectedWinners = new List<Transform> { staticWinner };

    //    // Ensure player is included if playerWinner is true
    //    if (playerWinner && !selectedWinners.Contains(playerPosition))
    //    {
    //        selectedWinners.Add(playerPosition);
    //    }

    //    // Remove already selected winners from available list
    //    availableWinners.Remove(staticWinner);
    //    availableWinners.Remove(playerPosition);

    //    // Randomly select remaining winners until we have exactly 4 winners
    //    while (selectedWinners.Count < 4 && availableWinners.Count > 0)
    //    {
    //        Transform randomWinner = availableWinners[Random.Range(0, availableWinners.Count)];
    //        selectedWinners.Add(randomWinner);
    //        availableWinners.Remove(randomWinner);
    //    }

    //    // Start distributing chips to selected winners
    //    foreach (Transform winner in selectedWinners)
    //    {
    //        for (int i = 0; i < chipsToSend; i++)
    //        {
    //            GameObject chip = Instantiate(chipPrefab, tableCenter.position, Quaternion.identity, transform);
    //            chip.transform.SetAsLastSibling(); // Ensure it's rendered above other UI elements

    //            // Animate chip movement
    //            chip.transform.DOMove(winner.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() => Destroy(chip));

    //            yield return new WaitForSeconds(0.1f); // Delay between each chip movement
    //        }
    //    }
    //}
}

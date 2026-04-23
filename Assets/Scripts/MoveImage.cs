using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class MoveImage : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] float rate;
    [SerializeField] float stay;
    [SerializeField] float duration;

    [Header("Data")]
    [SerializeField] string[] userNames;
    [SerializeField] string[] games;
    [SerializeField] Sprite[] sprites;

    [Header("UI")]
    [SerializeField] Image imgPic;
    [SerializeField] Text txtName;
    [SerializeField] Text txtGame;
    [SerializeField] Text txtResult;
    [SerializeField] RectTransform rectTransform;

    private Vector3 stPos;
    private Vector3 enPos;


    private void Start()
    {
        stPos = transform.position;
        enPos = transform.position;
        enPos.x = 300;
        stPos.y = -170;
        enPos.y = -170;

        StartCoroutine(IEStart());
    }


    private IEnumerator IEStart()
    {
        while (true)
        {
            StartCoroutine(IEMove(stPos, enPos));
            UpdateData();
            yield return new WaitForSecondsRealtime(stay);
            StartCoroutine(IEMove(enPos, stPos));
            yield return new WaitForSecondsRealtime(rate);
        }
    }

    private IEnumerator IEMove(Vector2 start, Vector2 end)
    {
        float elapsedTime = 0;
        while (elapsedTime < duration)
        {
            rectTransform.anchoredPosition = Vector2.Lerp(start, end, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        rectTransform.anchoredPosition = end;
    }


    private void UpdateData()
    {
        imgPic.sprite = sprites[Random.Range(0, sprites.Length)];
        txtName.text = userNames[Random.Range(0, userNames.Length)];
        txtGame.text = games[Random.Range(0, games.Length)];
        txtResult.text = Random.Range(10000, 60000).ToString();
    }


    // public float speed = 1.0f; // Speed of movement
    // public float reactivationDelay = 10.0f; // Delay for reactivating the targetGameObject

    // private bool isMovingLeft = true;
    // private bool hasMovedLeft = false;
    // private bool isMovingRight = false;
    // private float timer = 0.0f;

    // public Text nameText; // Reference to the UI text component
    // public GameObject targetGameObject; // Reference to the target GameObject to activate/deactivate
    // public Text numbertext;
    // private string[] gamerandomnames = { "Dragon VS Tiger", "Color Prediction" };
    // public Text Gamenamee;


    // // Array of random names
    // private string[] randomNames = { "Sidhant", "Karthik", "Shree", "Akshay", "sohel", "snehal", "Rakesh", "dheeraj", "Sohan", "Narwade" };

    // private bool isImageActive = false; // Flag to track if the image is active

    // void Start()
    // {
    //     Vector3 topRightCorner = new Vector3(Screen.width, Screen.height, 0);
    //     Vector3 initialPosition = Camera.main.ScreenToWorldPoint(topRightCorner);
    //     initialPosition.z = 0; // Ensure the object stays on the 2D plane
    //     transform.position = initialPosition;

    //     StartCoroutine(ReactivateTarget());
    // }

    // IEnumerator ReactivateTarget()
    // {
    //     while (true)
    //     {
    //         // Wait for reactivationDelay seconds
    //         yield return new WaitForSeconds(reactivationDelay);

    //         // Activate the targetGameObject
    //         targetGameObject.SetActive(true);
    //     }
    // }

    // void Update()
    // {
    //     timer += Time.deltaTime;

    //     // Move left for 2 seconds
    //     if (isMovingLeft && timer <= 2.0f)
    //     {
    //         transform.Translate(Vector3.left * speed * Time.deltaTime);
    //         hasMovedLeft = true;

    //         // Set a random name when the image starts moving left
    //         if (!isImageActive)
    //         {
    //             SetRandomName();
    //             Setrandomnumber();
    //             setgamerandomnames();
    //             isImageActive = true;
    //         }
    //     }
    //     // Stop moving left after 2 seconds
    //     else if (hasMovedLeft && !isMovingRight && timer <= 5.0f)
    //     {
    //         isMovingLeft = false;
    //     }
    //     // Start moving right after 3 seconds of delay
    //     else if (timer > 5.0f && timer <= 8.0f)            //>5.0f   &&  timer <= 8.0f
    //     {
    //         isMovingRight = true;
    //         isMovingLeft = false;

    //         // Activate the image when moving right
    //         targetGameObject.SetActive(true);
    //         isImageActive = false; // Reset isImageActive flag for the next left movement
    //     }
    //     // Move right for 2 seconds
    //     else if (isMovingRight && timer > 8.0f && timer <= 10.0f)
    //     {
    //         transform.Translate(Vector3.right * speed * Time.deltaTime);
    //     }
    //     // Stop moving right after 2 seconds
    //     else if (isMovingRight && timer > 20.0f && timer <= 22.0f)   //10.0f                //12.0f
    //     {
    //         isMovingRight = false;
    //     }
    //     // Reset timer and flags after completing one cycle
    //     else if (timer > 22.0f)
    //     {
    //         timer = 0.0f;
    //         isMovingLeft = true;
    //         hasMovedLeft = false;
    //     }
    // }


    // // Method to set a random name
    // void SetRandomName()
    // {
    //     // Select a random name from the array and set it as the text
    //     int randomIndex = Random.Range(0, randomNames.Length);
    //     nameText.text = randomNames[randomIndex];
    // }

    // void Setrandomnumber()
    // {
    //     // Generate a random number within the range of 400 to 1000
    //     int randomNumber = Random.Range(400, 1001); // Note: The maximum value is exclusive, so use 1001 to include 1000.

    //     // Convert the random number to a string and set it as the text
    //     numbertext.text = randomNumber.ToString();
    // }

    // void setgamerandomnames()
    // {
    //     int randomgamenames = Random.Range(0, gamerandomnames.Length);
    //     Gamenamee.text = gamerandomnames[randomgamenames];
    // }
}
using UnityEngine;
using UnityEngine.UI;

public class Profiles : MonoBehaviour
{
    [SerializeField] Image pic;
    [SerializeField] Text nameTxt;
    [SerializeField] Sprite[] allDummyPics;

    private string[] allDummyNames = new string[]
        {
            "Sumit", "Rahul", "Ratan", "Raha", "Piyush", "Tillu", "Bhavesh", "Rohit", "Ritik", "Karan",
            "Sonu", "Ravi", "Vishal", "Vikash", "Rakesh", "Uttam", "Adit", "Mohit", "Mohan", "Jugesh",
            "Rocky", "Amit", "Abhay", "Sanjay", "Badal", "Bittu", "Sunil", "Jitu", "Vinay", "Vicky",
            "Patel", "Pawan", "Nageshawar", "Pintu ji", "Pradeep", "Sudarsan", "Nakul", "Namit", "Mohal lal",
            "Rajesh", "Rinku", "Krishana", "Shiva", "Shibu", "Rupesh", "Sibham", "Sameer", "Ronak", "Pradeep",
            "Mohit baba", "Santosh", "Anjali", "Sita", "Lalita", "Sujita", "Golu", "Praman", "Nitesh", "Bhuneshawar",
            "Sankar", "Asutosh", "Anuj", "Anash", "Roshan", "Neha", "Rekha", "Anju", "Rakhi", "Sima", "Muskan",
            "Khushi", "Pushapa", "Anchal", "Punam", "Anushaka", "Himanshi", "Gudiya", "Arohi", "Ritika", "Sunita", "Mehak",
            "Mahi", "Roshani", "Chitra", "Anushaka", "Shakshi", "Reshama", "Doli", "Chaman", "Pinki", "Rinki", "Arati", "Komal"
        };


    private void Awake()
    {
        UpdateProfile();
        DTcontroller.starCall += UpdateProfile;
    }

    private void OnDestroy()
    {
        DTcontroller.starCall -= UpdateProfile;
    }

    private void UpdateProfile()
    {
        nameTxt.text = allDummyNames[Random.Range(0, allDummyNames.Length)];
        pic.sprite = allDummyPics[Random.Range(0, allDummyPics.Length)];
    }
}
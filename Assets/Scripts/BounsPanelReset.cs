using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BounsPanelReset : MonoBehaviour
{
    // Start is called before the first frame update
    public Text mainTxt;
    public GameObject dropDown;

    private void OnEnable()
    {
        mainTxt.text=dropDown.transform.GetChild(0).gameObject.GetComponent<Text>().text;
        dropDown.SetActive(false);

        ReferAndEarn bounsPanelReset = FindObjectOfType<ReferAndEarn>();

       
        //bounsPanelReset.SpecificRecordRequest(t);


    }

    public void UpdateMainText(Text text)
    {
        mainTxt.text=text.text;
        dropDown.SetActive(false);
    }
}

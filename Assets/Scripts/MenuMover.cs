using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuMover : MonoBehaviour
{
    public Sprite normalColor;
    public Sprite selectedColor;
    public Button[] btns;
    public float animationDuration; // duration of animation
    public RectTransform panel; // the UI panel to animate

    [Header("Only for font size upated on button clicks")]
    public bool NeedTextSizeUpdate;
    public int normalfont;
    public int selectedfont;
    void Start()
    {
        btns[0].GetComponent<Image>().sprite = selectedColor;

        if(NeedTextSizeUpdate)
        {
            btns[0].transform.GetChild(0).GetComponent<Text>().resizeTextMaxSize = selectedfont;
        }
    }
    public void BottomButtonClicked(Button btn)
    {
       // SoundBase.Instance.PlayOneShot(SoundBase.Instance.click);
        var selectedButton = EventSystem.current.currentSelectedGameObject.GetComponent<Button>();

        for (int i = 0; i < btns.Length; i++)
        {
            if ((selectedButton == btns[i]))
            {
                btns[i].GetComponent<Image>().sprite = selectedColor;
                if (NeedTextSizeUpdate)
                    btns[i].transform.GetChild(0).GetComponent<Text>().resizeTextMaxSize = selectedfont;
            }
            else
            {
                btns[i].GetComponent<Image>().sprite = normalColor;
                if (NeedTextSizeUpdate)
                    btns[i].transform.GetChild(0).GetComponent<Text>().resizeTextMaxSize = normalfont;

            }
        }
    }

    public void ManualChangeButtonImage(int val)
    {
        btns[val].GetComponent<Image>().sprite = selectedColor;
        for (int i = 0; i < btns.Length; i++)
        {
            if ((val == i))
            {
                btns[i].GetComponent<Image>().sprite = selectedColor;
                btns[i].transform.GetChild(0).GetComponent<Text>().resizeTextMaxSize = selectedfont;
            }
            else
            {
                btns[i].GetComponent<Image>().sprite = normalColor;
                btns[i].transform.GetChild(0).GetComponent<Text>().resizeTextMaxSize = normalfont;

            }
        }
    }
   
}

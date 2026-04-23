using System.Collections;
using System.Collections.Generic;
using TheraBytes.BetterUi;
using UnityEngine;
using UnityEngine.UI;

public class BetPopupSetting : MonoBehaviour
{
    public WinGoGameManager winGoGameManager;
    public int Id;
    public Image HederBgImage;
    public Image HederTxtBgImage;
    public Text headerTxt;

    public Image quantityImageplus;
    public Image quantityImageminu;
    public Image fotterImge;
    public Text foterTxt;
    public InputField inputField;

    public Button minsBtn;


    public BetterToggle[] amountToggles;

    public BetterToggle[] bettingToggles;

    public Sprite[] TogleOnSprite;
    public Sprite[] TogleOffSprite;
    public Sprite[] headerBgSprite;
    public Sprite[] headerTxtBgSprite;
    public Sprite[] quantityplusSprite;
    public Sprite[] quantityminusSprite;
    public Sprite[] fotterSprite;
    public Color[] hearderTxtColor;

    int AmountValue;
    int multiper;
    public void UpdatePopupColor()
    {
        amountToggles[0].isOn = true;
        bettingToggles[0].isOn = true;
        HederBgImage.sprite = headerBgSprite[Id];
        HederTxtBgImage.sprite = headerTxtBgSprite[Id];
        quantityImageplus.sprite = quantityplusSprite[Id];
        quantityImageminu.sprite = quantityminusSprite[Id];
        fotterImge.sprite = fotterSprite[Id];
        headerTxt.color = hearderTxtColor[Id];

        string val="";
        if (Id == 10)
        {
            val = "Green";
        }
        if (Id == 11)
        {
            val = "Violet";
        } if (Id == 12)
        {
            val = "Red";
        }if (Id == 13)
        {
            val = "Small";
        }if (Id == 14)
        {
            val = "Big";
        }
        if (Id <= 9)
            headerTxt.text = "Choose " + Id;
        else
        headerTxt.text = "Choose " + val;

    }


    void OffToggleOnCustomeValue(int val)
    {
        Debug.Log("my Val"+val);
        if (val == 1)
        {
            bettingToggles[0].isOn = true;
        }
        else if (val == 5)
        {
            bettingToggles[1].isOn = true;
        } 
        else if (val == 10)
        {
            bettingToggles[2].isOn = true;
        } 
        else if (val == 20)
        {
            bettingToggles[3].isOn = true;
        } 
        else if (val == 50)
        {
            bettingToggles[4].isOn = true;
        } 
        else if (val == 100)
        {
            bettingToggles[5].isOn = true;
        }
        else 
        {
            bettingToggles[6].isOn = true;
        }

    }

    public void OpenWithId(int id)
    {
        Id = id;
    }

    private void OnEnable()
    {
        inputField.text = 1.ToString();
        UpdatePopupColor();
        BTN_OnEnterText();
    }


    public void OnToggleOn(Image image)
    {
        image.sprite = TogleOnSprite[Id];
    }
    public void OnToggleOFF(Image image)
    {
        image.sprite = TogleOffSprite[Id];
    }

   
    public void MinusBtnAndDisable(bool val)
    {
        if (val)
        {
            minsBtn.enabled = val;
            quantityImageminu.sprite = quantityminusSprite[Id];
        }
        else
        {
            minsBtn.enabled = val;
            quantityImageminu.sprite = TogleOffSprite[Id]; 
        }
    }
    public void BTN_Add()
    {
        int v =  int.Parse(inputField.text); 
        v++;
        inputField.text = v.ToString();
        BTN_OnEnterText();
    } 
    public void BTN_Minus()
    {
        int v = int.Parse(inputField.text);
        v--;
        inputField.text = v.ToString();
        BTN_OnEnterText();
    }


    public void BTN_OnEnterText()
    {
        if (!string.IsNullOrEmpty(inputField.text))
        {
            multiper = int.Parse(inputField.text);
            
            UpdateTotalText(AmountValue);
        }
        else
        {
            multiper = 0;
            UpdateTotalText(AmountValue);
        }
        OffToggleOnCustomeValue(int.Parse(inputField.text));
    }
    public void BTN_multiplayTotalAMount(int val)
    {
         multiper = val;
        inputField.text = multiper.ToString();
        UpdateTotalText(AmountValue);
    }
    public void SetBetAmount(Text amount)
    {
        AmountValue = int.Parse(amount.text);
       

        UpdateTotalText(AmountValue);
    }

    int totalAmount = 0;
    public void UpdateTotalText(int amout=0)
    {
        if (multiper <= 1)
        {
            MinusBtnAndDisable(false);
        }
        else
        {
            MinusBtnAndDisable(true);

        }
        totalAmount = AmountValue*multiper;
        foterTxt.text = "Total Amount " + totalAmount;

       
    }


    public void PlaceBetRequest()
    {
        string val = "";
        if (Id == 10)
        {
            val = "green";
        }
        else if (Id == 11)
        {
            val = "violet";
        }
        else if (Id == 12)
        {
            val = "red";
        }
        else if (Id == 13)
        {
            val = "small";
        }
        else if (Id == 14)
        {
            val = "big";
        }
        else
        {
            val = null;
        }


        winGoGameManager.PlaceBet(totalAmount,Id,val);
    }

}

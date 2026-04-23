using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChipSelectedAnimation : MonoBehaviour
{
    public float animTime;
    [System.Serializable]
    public struct ImageData
    {
        public Image image;
        public float upPosition;
        public float downPosition;
        public bool isUp;
        public int amount;
    }

    public ImageData[] imageData; // Array of ImageData for each image
    int current_clickindex;
    private void OnEnable()
    {
        current_clickindex = 0;
        DTcontroller.WinerCall += MOveDownAll;
        Counter.OnBalanceUpdate += UpdateCoinStatus;
        //  MOveDownAll();
    }

    private void OnDisable()
    {
        DTcontroller.WinerCall -= MOveDownAll;
        Counter.OnBalanceUpdate -= UpdateCoinStatus;
    }

    // public void TestMe(int t)
    // {
    //     Debug.Log("test Me" + t);
    // }

    public bool IsUp(int index)
    {
       return imageData[index].isUp;
    }

    public void OnImageClick(int index)
    {
        Debug.Log("sameClicked " + index);

        for (int i = 0; i < imageData.Length; i++)
        {
            if (i != index && imageData[i].isUp)
            {
                imageData[i].image.rectTransform.DOLocalMoveY(imageData[i].downPosition, animTime).SetEase(Ease.InOutQuad);
                imageData[i].isUp = false;
            }

            if (i == index)
            {
                if (imageData[i].isUp)
                {
                    imageData[i].image.rectTransform.DOLocalMoveY(imageData[i].downPosition, animTime).SetEase(Ease.InOutQuad);
                    imageData[i].isUp = false;
                }
                else
                {
                    imageData[i].image.rectTransform.DOLocalMoveY(imageData[i].upPosition, animTime).SetEase(Ease.InOutQuad);
                    imageData[i].isUp = true;
                }
            }
        }

    }

    void MOveDownAll()
    {
        //for (int i = 0; i < imageData.Length; i++)
        //{
        //    imageData[i].image.rectTransform.DOLocalMoveY(imageData[i].downPosition, animTime)
        //        .SetEase(Ease.InOutQuad);
        //    imageData[i].isUp = false;

        //}
    }

    public void SetChipDataFromServer(Image img, int index, int amount)
    {
        imageData[index].image = img;
        imageData[index].isUp = false;
        imageData[index].upPosition = -79f;
        imageData[index].downPosition = -94f;
        imageData[index].amount = amount;
    }

    internal ImageData GetChip(int coin)
    {
        for (int i = 0; i < imageData.Length; i++)
        {
            if (imageData[i].image && imageData[i].amount == coin) return imageData[i];
        }

        return imageData[imageData.Length - 1];
    }

    internal void UpdateCoinStatus(string sign, float balance)
    {
        for (int i = 0; i < imageData.Length; i++)
        {
            if (imageData[i].image == null) break;

            Button chipButton = imageData[i].image.GetComponent<Button>();

            if (chipButton)
            {
                if (imageData[i].amount >= balance)
                {
                    chipButton.interactable = false;
                    imageData[i].image.rectTransform.DOLocalMoveY(imageData[i].downPosition, animTime).SetEase(Ease.InOutQuad);
                    imageData[i].isUp = false;
                }
                else
                {
                    chipButton.interactable = true;
                }
            }
        }
    }
}
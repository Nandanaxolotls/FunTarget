using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static RummyController;
/// <summary>
/// Make sure this script is attached on one of the UI object
/// </summary>
public class InputManager : MonoBehaviour, IPointerDownHandler,
    IPointerUpHandler, IDragHandler
{
    public HorizontalLayoutGroup horizontalLayoutGroup;
    public ContentSizeFitter sizefilter;
    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>())
        {
            if(eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>().IscardOnOpenDeck)
            return;
        }
        ResetAllCardsPositions(eventData);
        horizontalLayoutGroup.enabled = true;
        sizefilter.enabled = true;
        if (CardManager.instance.SelectedCard != null)
        {
            CardManager.instance.MoveSelectedCard(eventData.position);
        }

    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>())
            return;
        if (eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>().IscardOnOpenDeck && !RummyController.Instance.isMyTurn)
        {
            return;
        }
        if (eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>().IscardOnOpenDeck && RummyController.Instance.isMyTurn)
        {
            return;
        }
        if (eventData.pointerCurrentRaycast.gameObject != null)
        {
            //Debug.Log("OnPointerDown " + eventData.pointerCurrentRaycast.gameObject.name);
            if (eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>() != null)
            {
                CardManager.instance.SelectCard(eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>());
                
                // Disable HorizontalLayoutGroup temporarily
                eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>().ToggleCardPosition(horizontalLayoutGroup,sizefilter);
               
            }
        }
    }


    public void ResetAllCardsPositions(PointerEventData eventData)
    {
        for (int i = 0; i < horizontalLayoutGroup.transform.childCount; i++)
        {
            if(horizontalLayoutGroup.transform.GetChild(i).GetComponent<CardView>())
            horizontalLayoutGroup.transform.GetChild(i).GetComponent<CardView>().isCardUp=false;
        }
        if(eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>())
        eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>().isCardUp = false;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerCurrentRaycast.gameObject != null && eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>())
        {
            //Debug.Log("OnPointerUp " + eventData.pointerCurrentRaycast.gameObject.name);
        }
        else
            return;
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        DropArea dropArea = null;

        foreach (var result in results)
        {
            Debug.Log(result.gameObject.name);
            dropArea = result.gameObject.GetComponent<DropArea>();

            if (dropArea != null)
            {
               // CardManager.instance.DropZone(dropArea.gameObject);
                //eventData.pointerCurrentRaycast.gameObject.transform.SetParent(dropArea.gameObject.transform);
                Debug.Log($"drop {dropArea.gameObject.name}");
                break;
            }
        }
        if (dropArea && RummyController.Instance.isMyTurn)
        {
            if (!RummyController.Instance.isCardPicked)
            {
                if(eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>().IscardOnOpenDeck)
                {
                    CardManager.instance.SelectedCard = eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>();
                    RummyController.Instance.isCardPicked = true;
                    CardManager.instance.PickedCardByMeFromOpenDeck(
                        eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>().cardRank,
                        eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>().cardSuit
                        );
                    CardManager.instance.SelectedCard = null;
                    Destroy(eventData.pointerCurrentRaycast.gameObject);
                }
                else
                {
                    CardManager.instance.OnCardRelease();
                    return;
                }
            }

            else if (!RummyController.Instance.isCardDroped&& CardManager.instance.SelectedCard)
            {
                if (!CardManager.instance.SelectedCard.transform.GetComponentInParent<CardView>().IscardOnOpenDeck)
                {
                    RummyController.Instance.isCardDroped = true;
                    eventData.pointerCurrentRaycast.gameObject.GetComponent<CardView>().IscardOnOpenDeck = true;
                    CardManager.instance.OnCardRelease(dropArea.gameObject);
                }

            }
            else
                CardManager.instance.OnCardRelease();
            
        }
        else
            CardManager.instance.OnCardRelease();

        if(RummyController.Instance.isCardPicked&& RummyController.Instance.isCardDroped)
        {
            RummyController.Instance.isMyTurn=false;
       
        }
    }
}

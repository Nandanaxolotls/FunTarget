using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HideAnimation : MonoBehaviour
{
    public void HideObject()
    {
        this.gameObject.SetActive(false);
    }

    public void SendWinerChip()
    {
        BetManager.startChipMover = true;
    } 
    public void DoneWinerChip()
    {
        BetManager.startChipMover = false;
        DTcontroller.startWinerSpriteMove?.Invoke();
        //DTcontroller.mover = true;
        Invoke(nameof(StopMover),1f);
    }

    void StopMover()
    {
        DTcontroller.mover = false;
    }
}

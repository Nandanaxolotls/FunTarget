using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopPanelScript : MonoBehaviour
{
    ShopManager shopManager;

    private void OnEnable()
    {
        if (shopManager == null)
        shopManager=FindObjectOfType<ShopManager>();

        shopManager.LoadFromServer();
    }

    
}

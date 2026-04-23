using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenManualPanel : MonoBehaviour
{
    ShopManager shopManager;

    private void OnEnable()
    {
        shopManager = FindObjectOfType<ShopManager>();
        if (shopManager != null )
        shopManager.UpdateFormData();
    }
}

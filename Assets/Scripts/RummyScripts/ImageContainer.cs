using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ImageContainer : MonoBehaviour
{
    public Transform imageContainer; // Drag your main container (e.g., a panel) here in the inspector
    public GameObject imagePrefab;   // The prefab of your image object

    private void Start()
    {
        // Create three sets with three images each
        for (int setIndex = 0; setIndex < 3; setIndex++)
        {
            CreateImageSet(3);
            AddSpaceBetweenSets();
        }

        // Create a set with a single image
        CreateImageSet(1);
    }

    private void CreateImageSet(int numImages)
    {
        // Create a new set (horizontal layout group)
        GameObject imageSet = new GameObject("ImageSet");
        HorizontalLayoutGroup horizontalLayoutGroup = imageSet.AddComponent<HorizontalLayoutGroup>();
        horizontalLayoutGroup.childControlWidth = false; // Allow images to have their own width
        imageSet.transform.SetParent(imageContainer, false);

        // Add images to the set
        for (int i = 0; i < numImages; i++)
        {
            GameObject image = Instantiate(imagePrefab, imageSet.transform);
            // Customize image properties as needed
        }
    }

    private void AddSpaceBetweenSets()
    {
        // Add some space between sets
        GameObject space = new GameObject("Space");
        LayoutElement layoutElement = space.AddComponent<LayoutElement>();
        layoutElement.minWidth = 350f; // Adjust the space width as needed
        space.transform.SetParent(imageContainer, false);
    }
}

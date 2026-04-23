using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DraggableComponent : MonoBehaviour, IEndDragHandler
{
	//public event Action<PointerEventData> OnBeginDragHandler;
	//public event Action<PointerEventData> OnDragHandler;
	public event Action<PointerEventData, bool> OnEndDragHandler;
	public bool FollowCursor { get; set; } = true;
	public Vector3 StartPosition;
	public bool CanDrag { get; set; } = true;

	private RectTransform rectTransform;
	private Canvas canvas;

	private void Awake()
	{
		Debug.Log(this.gameObject.name);
		rectTransform = GetComponent<RectTransform>();
		canvas = GetComponentInParent<Canvas>();
	}

	

	public void OnDrag(PointerEventData eventData)
	{
		//if (!CanDrag)
		//{
		//	return;
		//}

		//OnDragHandler?.Invoke(eventData);

		//if (FollowCursor)
		//{
		//	//rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
		//}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (!CanDrag)
		{
			return;
		}

		var results = new List<RaycastResult>();
		EventSystem.current.RaycastAll(eventData, results);

		DropArea dropArea = null;

		foreach (var result in results)
		{
			dropArea = result.gameObject.GetComponent<DropArea>();

			if (dropArea != null)
			{
				break;
			}
		}

		if (dropArea != null)
		{
			if (dropArea.Accepts(this))
			{
				dropArea.Drop(this);
				OnEndDragHandler?.Invoke(eventData, true);
				return;
			}
		}

		//rectTransform.anchoredPosition = StartPosition;
		OnEndDragHandler?.Invoke(eventData, false);
	}

	
}

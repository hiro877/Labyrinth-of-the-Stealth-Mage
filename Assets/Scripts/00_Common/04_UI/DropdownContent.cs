using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DropdownContent : MonoBehaviour, ISelectHandler
{
    [SerializeField] private DropDownController dropDownController;
    public void OnSelect(BaseEventData eventData)
    {
        // Debug.Log("OnSelect()");
        dropDownController.OnSelect();
    }
}

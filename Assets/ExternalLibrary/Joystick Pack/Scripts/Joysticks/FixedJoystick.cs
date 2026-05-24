using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class FixedJoystick : Joystick
{
    // private Button[] dpads;
    // private void Awake() {
    //     dpads = transform.GetChild(1).gameObject.GetComponentsInChildren<Button>();
    // }

    // public override void OnPointerDown(PointerEventData eventData)
    // {
    //     Debug.Log("1111111111111111");
    //     // OnDrag(eventData);
    // }

    // private void Update() {
    //     SelectDpad();
    // }
    // private void SelectDpad(){
    //     float rad = Mathf.Atan2(Direction.y, Direction.x);
    //     float deg = rad * Mathf.Rad2Deg;
    //     // Debug.Log(deg);
    //     // Debug.Log(Mathf.Atan2(0, 1) * Mathf.Rad2Deg);   // output: 0
    //     // Debug.Log(Mathf.Atan2(1, 0) * Mathf.Rad2Deg);   // output: 90
    //     // Debug.Log(Mathf.Atan2(0, -1) * Mathf.Rad2Deg);  // output: 180
    //     // Debug.Log(Mathf.Atan2(-1, 0) * Mathf.Rad2Deg);  // output: -90
    //     if(-180f < deg && deg <= -135f)dpads[3].Select();
    //     else if(-135f < deg && deg <= -45f)dpads[2].Select();
    //     else if(-45f < deg && deg <= 45f)dpads[1].Select();
    //     else if(45f < deg && deg <= 135f)dpads[0].Select();
    //     else if(135f < deg && deg <= 180f)dpads[3].Select();
    //     else {
    //         // do nothing
    //     }
    // }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SellectButtonForSlider : MonoBehaviour
{
#if UNITY_IOS || UNITY_ANDROID
    private void Awake() {
        this.gameObject.SetActive(false);
    }
#endif

}

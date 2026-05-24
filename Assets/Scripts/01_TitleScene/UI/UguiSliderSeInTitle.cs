using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Selectable))]
public class UguiSliderSeInTitle : MonoBehaviour, IPointerEnterHandler, IMoveHandler
{
    private Selectable selectable;

    // If these are null, AudioManager's default UI SE clips are used.
    [SerializeField] private AudioClip slidered;
    [SerializeField] private AudioClip highlited;

    public bool isIgnoreOnValueChanged { private get; set; } = false;

    private Selectable Selectable
    {
        get
        {
            if (selectable == null)
            {
                selectable = GetComponent<Selectable>();
            }

            return selectable;
        }
    }

    public void OnPointerEnter(PointerEventData data)
    {
#if UNITY_STANDALONE || UNITY_WEBGL
        PlayUiSe(highlited, AudioManager.SePlayMode.PointerSelect);
#endif
    }

    public void OnMove(AxisEventData eventData)
    {
#if UNITY_STANDALONE || UNITY_WEBGL
        if (eventData.selectedObject == gameObject) return;

        PlayUiSe(highlited, AudioManager.SePlayMode.Select);
#endif
    }

    public void OnValueChanged()
    {
        if (isIgnoreOnValueChanged) return;

        PlaySliderSe(slidered, AudioManager.SePlayMode.Click);
    }

    private void PlayUiSe(AudioClip clip, AudioManager.SePlayMode mode)
    {
        if (Selectable == null || !Selectable.interactable) return;
        if (TitleManager.instance == null) return;

        TitleManager.instance.PlayUiSe(clip, mode);
    }

    private void PlaySliderSe(AudioClip clip, AudioManager.SePlayMode mode)
    {
        if (Selectable == null || !Selectable.interactable) return;
        if (TitleManager.instance == null) return;

        TitleManager.instance.PlaySeOnSliderChanged(clip, mode);
    }
}

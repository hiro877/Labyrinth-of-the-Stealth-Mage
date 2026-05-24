using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Selectable))]
public class UguiButtonSeInStage : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, ISubmitHandler, IMoveHandler
{
    private Selectable selectable;

    // If these are null, AudioManager's default UI SE clips are used.
    [SerializeField] private AudioClip clicked;
    [SerializeField] private AudioClip highlited;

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

    public void OnPointerClick(PointerEventData data)
    {
        if (data.button != PointerEventData.InputButton.Left) return;

        PlaySe(clicked, AudioManager.SePlayMode.PointerClick);
    }

    public void OnPointerEnter(PointerEventData data)
    {
#if UNITY_STANDALONE || UNITY_WEBGL
        PlaySe(highlited, AudioManager.SePlayMode.PointerSelect);
#endif
    }

    public void OnSubmit(BaseEventData eventData)
    {
        PlaySe(clicked, AudioManager.SePlayMode.Click);
    }

    public void OnMove(AxisEventData eventData)
    {
#if UNITY_STANDALONE || UNITY_WEBGL
        if (eventData.selectedObject == gameObject) return;

        PlaySe(highlited, AudioManager.SePlayMode.Select);
#endif
    }

    private void PlaySe(AudioClip clip, AudioManager.SePlayMode mode)
    {
        if (Selectable == null || !Selectable.interactable) return;
        if (MainGameScene.instance == null) return;

        MainGameScene.instance.PlayUiSe(clip, mode);
    }
}

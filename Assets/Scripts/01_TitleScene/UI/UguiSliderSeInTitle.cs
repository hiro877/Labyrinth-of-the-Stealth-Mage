// using UnityEngine;
// using UnityEngine.EventSystems;
// using UnityEngine.UI;
// // using UtageExtensions;

// public class UguiSliderSeInTitle : MonoBehaviour, IPointerEnterHandler, IMoveHandler
// {
//     Selectable Selectable { get { return this.GetComponentCache(ref selectable); } }
//     Selectable selectable;

//     //Slide時のSE
//     [SerializeField] private AudioClip slidered;
    
//     //ハイライト時のSE
//     [SerializeField] private AudioClip highlited;
//     private bool isPointerClicked;
//     public bool isIgnoreOnValueChanged{private get; set;} = false;

//     // // クリックイベントでSEを鳴らさない
//     // public void OnPointerClick(PointerEventData data)
//     // {
//     // 	//左クリックのみに反応
//     // 	if(data.button != PointerEventData.InputButton.Left) return;
//     // 	/* add Hiro877 */
//     // 	CheckPointManager.instance.SetSePlayMode(AudioManager.SePlayMode.PointerClick);
//     // 	/* end Hiro877 */
//     // 	// PlayeSe(clickedPlayMode, clicked);
//     // }


//     // ハイライトでSEを鳴らす
//     public void OnPointerEnter(PointerEventData data)
//     {
// #if UNITY_STANDALONE
//         // /* add Hiro877 */
//         // if(!CheckPointManager.instance.CheckPlaySe(AudioManager.SePlayMode.PointerSelect)) return;
//         // /* end Hiro877 */
//         // PlayeSe(SoundPlayMode.Add, highlited);
//         PlayeSe(highlited, AudioManager.SePlayMode.Select);
// #endif
//     }

//     // キー移動でSE鳴らす
//     public void OnMove(AxisEventData eventData)
//     {
// #if UNITY_STANDALONE
//         if (eventData.selectedObject == this.gameObject) return;
//         // PlayeSe(SoundPlayMode.Add, highlited);
//         // PlayeSe(highlited, AudioManager.SePlayMode.Select);
//         TitleManager.instance.PlaySe(highlited, AudioManager.SePlayMode.Select);
// #endif
//     }

//     // SliderイベントでSEを鳴らす
//     public void OnValueChanged()
//     {
//         if(isIgnoreOnValueChanged) return;
//         // if(!CheckPointManager.instance.IsOnMenuStage()) return;
//         PlayeSe(slidered, AudioManager.SePlayMode.Click);
//     }
//     private void PlayeSe(AudioClip clip, AudioManager.SePlayMode mode)
//     {
//         // if (Selectable == null) return;
//         // if (!Selectable.interactable) return;

//         // if (clip != null)
//         // {
//         //     SoundManager soundManager = SoundManager.GetInstance();

//         //     if (soundManager)
//         //     {
//         //         soundManager.PlaySe(clip, clip.name, playMode);
//         //     }
//         //     else
//         //     {
//         //         AudioSource.PlayClipAtPoint(clip, Vector3.zero);
//         //     }
//         // }
//         TitleManager titleManager = TitleManager.instance;

//         if (titleManager)
//         {
//             titleManager.PlaySeOnSliderChanged(clip, mode);
//         }
//     }
// }

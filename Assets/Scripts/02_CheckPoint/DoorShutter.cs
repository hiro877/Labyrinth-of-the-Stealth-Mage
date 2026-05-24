using UnityEngine;
using Hiro877.Utils;

public class DoorShutter : MonoBehaviour
{
    [SerializeField] public Generic4DirectState enterDirection;
    [SerializeField] public AudioClip enterSound;

    // private bool isOpend = false;
    // private Animator animator;
    // private void Start() {
    //     animator = this.gameObject.GetComponent<Animator>();
    // }
    // private void OnCollisionEnter2D(Collision2D collision) {
    //     if(collision.gameObject.tag=="Player"){
    //         animator.Play("doorshutter_open");
    //         // this.gameObject.GetComponent<Collider2D>().enabled = false;
    //     }
    // }
}

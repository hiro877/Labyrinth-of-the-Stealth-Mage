using UnityEngine;

public class SmokeController : MonoBehaviour
{
    private Animator animator;
    [SerializeField] private AudioClip castSound;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        if(castSound != null && MainGameScene.instance != null)
        {
            MainGameScene.instance.PlaySe(castSound);
        }
    }

    private void Update()
    {
        if (animator == null)
        {
            Destroy(gameObject);
            return;
        }

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (!animator.IsInTransition(0) && stateInfo.normalizedTime >= 1f)
        {
            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public class AnimationComponent
{
    protected Animator animator;
    ~AnimationComponent(){}
    public virtual void FixedUpdate(Player player){}
    public virtual void Dead(){}
}
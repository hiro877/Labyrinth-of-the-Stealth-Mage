using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;
public class EnemyManagerBase : MonoBehaviour
{
 
    void Awake()
    {
        Awake_();
    }

    private void Start() {
        Start_();
    }

    private void FixedUpdate() {
        FixedUpdate_();
    }

    void OnDestroy(){
        OnDestroy_();
    }

    public virtual void Awake_()
    {

    }
    public virtual void Start_()
    {

    }
    public virtual void FixedUpdate_()
    {

    }
    public virtual void OnDestroy_()
    {

    }
    public virtual void GameOver(){

    }

    public delegate void audioPoling();
    public IEnumerator AudioChecking (audioPoling callback, AudioSource audiosource) {
        while(true) {
            if (!audiosource.isPlaying){
                callback();
                break;
            }
            yield return null;
        }
    }
}

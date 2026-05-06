using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Hiro877.Utils;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class ClearChildrenSprite : MonoBehaviour
{
    // Inspectorに表示されるプロパティ
    [Header("親のオブジェクト")]
    [SerializeField] Transform parent = null;
    [SerializeField] Transform parent2 = null;
    [SerializeField] float changAlpha = 0f;
    // 未使用
    // Start is called before the first frame update
    // void Start()
    // {
    // }

    // // 未使用
    // // Update is called once per frame
    // void Update()
    // {
    // }

#if UNITY_EDITOR
    [ContextMenu("ExecClearChildern2Sprite")]
    public void ExecClearChildern2Sprite()
    {
        // var children = new Transform[parent.childCount];
        for (var i = 0; i < parent.childCount; ++i)
        {
            SpriteRenderer[] childrenSpriteRenderers = parent.GetChild(i).GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer spriteRenderer in childrenSpriteRenderers)
            {
                SetAlpha(spriteRenderer, 0f);
            }
        }

    }

    [ContextMenu("ExecClearChildernSpriteInStage7MapObjects")]
    public void ExecSetChildernSpriteInStage7MapObjects()
    {
        for (var i = 0; i < parent.childCount; ++i)
        {
            for (var j = 0; j < parent.GetChild(i).childCount; ++j)
            {
                // for (var k = 0; k < parent.GetChild(i).GetChild(j).childCount; ++k)
                // {
                //     for (var l = 0; l < parent.GetChild(i).GetChild(j).GetChild(k).childCount; ++l)
                //     {
                //         SpriteRenderer[] childrenSpriteRenderers = parent.GetChild(i).GetChild(j).GetChild(k).GetChild(l).GetComponentsInChildren<SpriteRenderer>();
                //         foreach (SpriteRenderer spriteRenderer in childrenSpriteRenderers)
                //         {
                //             SetAlpha(spriteRenderer, changAlpha);
                //         }
                //     }

                // }
                SpriteRenderer[] childrenSpriteRenderers = parent.GetChild(i).GetChild(j).GetChild(1).GetComponentsInChildren<SpriteRenderer>();
                foreach (SpriteRenderer spriteRenderer in childrenSpriteRenderers)
                {
                    SetAlpha(spriteRenderer, changAlpha);
                }
            }
        }
    }
    private void SetAlpha(SpriteRenderer self, float alpha )
    {
        var color = self.color;
        color.a = alpha;
        self.color = color;
    }
#endif

    // For Debug
    public void DebugSetChildernSprite()
    {
        if(changAlpha==0f){
            changAlpha = 1f;
        }
        else{
            changAlpha = 0f;
        }
        // for (var i = 0; i < parent.childCount; ++i)
        // {
        //     for (var j = 0; j < parent.GetChild(i).childCount; ++j)
        //     {
        //         // for (var k = 0; k < parent.GetChild(i).GetChild(j).childCount; ++k)
        //         // {
        //         //     for (var l = 0; l < parent.GetChild(i).GetChild(j).GetChild(k).childCount; ++l)
        //         //     {
        //         //         SpriteRenderer[] childrenSpriteRenderers = parent.GetChild(i).GetChild(j).GetChild(k).GetChild(l).GetComponentsInChildren<SpriteRenderer>();
        //         //         foreach (SpriteRenderer spriteRenderer in childrenSpriteRenderers)
        //         //         {
        //         //             GameUtils.SetAlpha(spriteRenderer, changAlpha);
        //         //         }
        //         //     }
        //         // }
        //         Debug.Log(parent.GetChild(i).name);
        //         Debug.Log(parent.GetChild(i).GetChild(j).name);
        //         Debug.Log(parent.GetChild(i).GetChild(j).GetChild(1).name);
        //         SpriteRenderer[] childrenSpriteRenderers = parent.GetChild(i).GetChild(j).GetChild(1).GetComponentsInChildren<SpriteRenderer>();
        //         foreach (SpriteRenderer spriteRenderer in childrenSpriteRenderers)
        //         {
        //             SetAlpha(spriteRenderer, changAlpha);
        //         }
        //     }
        // }
        for (var j = 0; j < parent.GetChild(0).childCount; ++j)
        {
            SpriteRenderer[] childrenSpriteRenderers = parent.GetChild(0).GetChild(j).GetChild(1).GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer spriteRenderer in childrenSpriteRenderers)
            {
                GameUtils.SetAlpha(spriteRenderer, changAlpha);
            }
        }
    }

    public void DebugSetChildernSpriteInStage7C()
    {
        if(changAlpha==0f){
            changAlpha = 1f;
        }
        else{
            changAlpha = 0f;
        }
        for (var j = 0; j < parent.GetChild(0).childCount; ++j)
        {
            SpriteRenderer[] childrenSpriteRenderers = parent.GetChild(0).GetChild(j).GetChild(1).GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer spriteRenderer in childrenSpriteRenderers)
            {
                GameUtils.SetAlpha(spriteRenderer, changAlpha);
            }
        }

        for (var i = 0; i < parent2.childCount; ++i)
        {
            SpriteRenderer[] childrenSpriteRenderers = parent2.GetChild(i).GetChild(1).GetComponentsInChildren<SpriteRenderer>();
            foreach (SpriteRenderer spriteRenderer in childrenSpriteRenderers)
            {
                GameUtils.SetAlpha(spriteRenderer, changAlpha);
            }
        }
    }

    public void DebugSetChildernSpriteInStage3()
    {
        if(changAlpha==0f){
            changAlpha = 1f;
        }
        else{
            changAlpha = 0f;
        }
        for (var i = 0; i < parent.childCount; ++i)
        {
            SpriteRenderer spriteRenderer = parent.GetChild(i).GetChild(0).GetComponent<SpriteRenderer>();
            if(spriteRenderer != null){
                GameUtils.SetAlpha(spriteRenderer, changAlpha);
            }
        }
    }
    public void DebugSetChildernSpriteInStage1()
    {
        if(changAlpha==0f){
            changAlpha = 1f;
        }
        else{
            changAlpha = 0f;
        }
        for (var i = 0; i < parent.childCount; ++i)
        {
            SpriteRenderer spriteRenderer = parent.GetChild(i).GetComponent<SpriteRenderer>();
            if(spriteRenderer != null){
                GameUtils.SetAlpha(spriteRenderer, changAlpha);
            }
        }
    }

    public void DebugSetChildernSpriteInStage8()
    {
        if(changAlpha==0f){
            changAlpha = 1f;
        }
        else{
            changAlpha = 0f;
        }
        for (var i = 0; i < parent.childCount; ++i)
        {
            SpriteRenderer spriteRenderer = parent.GetChild(i).GetComponent<SpriteRenderer>();
            if(spriteRenderer != null){
                GameUtils.SetAlpha(spriteRenderer, changAlpha);
            }
        }

        for (var i = 0; i < parent2.childCount; ++i)
        {
            SpriteRenderer spriteRenderer = parent2.GetChild(i).GetComponent<SpriteRenderer>();
            if(spriteRenderer != null){
                GameUtils.SetAlpha(spriteRenderer, changAlpha);
            }
        }
    }

    // public void DebugSetAlphaCrystalBallet()
    // {
    //     if(changAlpha==0f){
    //         changAlpha = 1f;
    //     }
    //     else{
    //         changAlpha = 0f;
    //     }
    //     for (var i = 0; i < parent.childCount; ++i)
    //     {
    //         Enemy6Controller enemy6Controller = parent.GetChild(i).GetChild(0).GetComponent<Enemy6Controller>();
    //         if(enemy6Controller != null){
    //             enemy6Controller.CrystalBullet.DEBUG = true;
    //         }
    //     }
    // }
}

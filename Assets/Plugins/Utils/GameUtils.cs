using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Mathematics;
using UnityEngine.UI;
using TMPro;
using Hiro877.SaveLoad;
using System.IO;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Threading.Tasks;

namespace Hiro877.Utils {
    public enum GenericAnimState
    {
        Front,
        Back,
        Left,
        Right,
        Wait
    }

    public enum Generic4DirectState
    {
        Front,
        Back,
        Left,
        Right,
        None
    }
    public static class AnimatorUtils{
        public static void SetAnimation(Animator animator, GenericAnimState animState){
            switch (animState)
            {
                case GenericAnimState.Front:
                    animator.SetFloat("X", 0);
                    animator.SetFloat("Y", -1f);
                    break;
                case GenericAnimState.Back:
                    animator.SetFloat("X", 0);
                    animator.SetFloat("Y", 1f);
                    break;
                case GenericAnimState.Right:
                    animator.SetFloat("X", 1f);
                    animator.SetFloat("Y", 0);
                    break;
                case GenericAnimState.Left:
                    animator.SetFloat("X", -1f);
                    animator.SetFloat("Y", 0);
                    break;
                default:
                    // default state is BACK;
                    animator.SetFloat("X", 0);
                    animator.SetFloat("Y", 1f);
                    break;
            }
        }

        public static GenericAnimState VectorToGenericAnimState(Vector2 direction){
            if(direction == Vector2.up){
                return GenericAnimState.Back;
            } else if(direction == Vector2.down){
                return GenericAnimState.Front;
            } else if(direction == Vector2.right){
                return GenericAnimState.Right;
            } else if(direction == Vector2.left){
                return GenericAnimState.Left;
            } else{
                //do nothing
                Debug.Log("<color=red>AnimatorUtils.VectorToGenericAnimState(): Anomaly Sequence. currentDirerction="+direction + "</color>");
                return GenericAnimState.Back;
                }
        }
    }
    public static class LocalizeUtils{
        public static void ChangeLocalization(int intKey){
            /* 
                input: PlayerSceneData.languageValue

                From: 
                 - Start() in CanvasManagerCP.cs
             */
            // Debug.Log("ChangeLocalization: " + intKey);
            string key = "ja";
            switch (intKey)
            {
                case 0:
                    break;
                case 1:
                    key = "en";
                    break;
                case 2:
                    // key = "zh-Hans";
                    break;
                default:
                    key=null;
                    break;
            }
            if(key!=null){
                var _ = ChangeSelectedLocale(key);
            }

        }
        private static async Task ChangeSelectedLocale(string locale)
        {
            LocalizationSettings.SelectedLocale = Locale.CreateLocale(locale);
            await LocalizationSettings.InitializationOperation.Task;
        }
    }
    public static class GameUtils{
        public static void SetAlpha(SpriteRenderer self, float alpha )
        {
            // Debug.Log("SetAlpha(SpriteRenderer self, float alpha )");
            if(self==null) return;
            // Debug.Log(alpha);
            // if(self.color.a == alpha) return;
            // Debug.Log(alpha);

            var color = self.color;
            color.a = alpha;
            self.color = color;
        }

        public static void SetAlphaUiImage(Image self, float alpha )
        {
            var color = self.color;
            color.a = alpha;
            self.GetComponent<Image>().color = color;
        }

        public static void GetXY(Vector3 worldPosition, Vector3 originPosition, out int2 XY) {
            float cellSize = 1f;
            // Vector3 originPosition = new Vector3(-15f, -10f);
            int x = Mathf.FloorToInt((worldPosition - originPosition).x / cellSize);
            int y = Mathf.FloorToInt((worldPosition - originPosition).y / cellSize);
            XY = new int2(x, y);
        }

        public static Vector3 GetCentralCoordinate(Vector3 pos) {
            return new Vector3(Mathf.Floor(pos.x)+0.5f, Mathf.Floor(pos.y)+0.5f, 0f);
        }

        public static Generic4DirectState ReverseGeneric4DirectState(Generic4DirectState generic4DirectState){
            switch (generic4DirectState)
            {
                case Generic4DirectState.Front:
                    return Generic4DirectState.Back;
                case Generic4DirectState.Back:
                    return Generic4DirectState.Front;
                case Generic4DirectState.Right:
                    return Generic4DirectState.Left;
                case Generic4DirectState.Left:
                    return Generic4DirectState.Right;
                default:
                    return Generic4DirectState.None;
            }
        }

        public static Generic4DirectState ReverseGeneric4DirectState(GenericAnimState genericAnimState){
            switch (genericAnimState)
            {
                case GenericAnimState.Front:
                    return Generic4DirectState.Back;
                case GenericAnimState.Back:
                    return Generic4DirectState.Front;
                case GenericAnimState.Right:
                    return Generic4DirectState.Left;
                case GenericAnimState.Left:
                    return Generic4DirectState.Right;
                default:
                    return Generic4DirectState.None;
            }
        }

        public static Vector3 ConvertDirectStateToVec3(Generic4DirectState directionState){
            switch (directionState){
                case Generic4DirectState.Front:
                    return Vector3.down;
                case Generic4DirectState.Back:
                    return Vector3.up;
                case Generic4DirectState.Right:
                    return Vector3.right;
                case Generic4DirectState.Left:
                    return Vector3.left;
                default:
                    return Vector3.zero;
            }
        }

        public static Vector3 ConvertDirectStateToVec2(Generic4DirectState directionState){
            switch (directionState){
                case Generic4DirectState.Front:
                    return Vector2.down;
                case Generic4DirectState.Back:
                    return Vector2.up;
                case Generic4DirectState.Right:
                    return Vector2.right;
                case Generic4DirectState.Left:
                    return Vector2.left;
                default:
                    return Vector2.zero;
            }
        }

        public static Vector3 ConvertDirectStateToRayCastOriginOffset(Generic4DirectState directionState, int adjacentNum){
            switch (directionState){
                case Generic4DirectState.Front:
                    // return Vector2.zero + Vector2.down*adjacentNum;
                    return new Vector2(0f, -0.01f) + Vector2.down*adjacentNum;
                case Generic4DirectState.Back:
                    // return Vector2.up + Vector2.up*adjacentNum;
                    return new Vector2(0f, 1.01f) + Vector2.up*adjacentNum;
                case Generic4DirectState.Right:
                    return new Vector2(0.51f, 0.5f) + Vector2.right*adjacentNum;
                case Generic4DirectState.Left:
                    return new Vector2(-0.51f, 0.5f) + Vector2.left*adjacentNum;
                default:
                    return Vector2.zero;
            }
        }
        public static Vector3 ConvertDirectStateToRayCastOriginOffsetForPlayer(Generic4DirectState directionState, int adjacentNum){
            switch (directionState){
                case Generic4DirectState.Front:
                    // return Vector2.zero + Vector2.down*adjacentNum;
                    return new Vector2(0f, -0.01f) + Vector2.down*adjacentNum;
                case Generic4DirectState.Back:
                    // return Vector2.up + Vector2.up*adjacentNum;
                    // return new Vector2(0f, 1.01f) + Vector2.up*adjacentNum;
                    return new Vector2(0f, 1.11f) + Vector2.up*adjacentNum;
                case Generic4DirectState.Right:
                    return new Vector2(0.51f, 0.5f) + Vector2.right*adjacentNum;
                case Generic4DirectState.Left:
                    return new Vector2(-0.51f, 0.5f) + Vector2.left*adjacentNum;
                default:
                    return Vector2.zero;
            }
        }
        public static float GetAngle(Vector2 start,Vector2 target)
        {
            Vector2 dt = target - start;
            float rad = Mathf.Atan2 (dt.y, dt.x);
            float degree = rad * Mathf.Rad2Deg;
            
            return degree;
        }
        public static Vector2 AngleTo4Direction(float degree)
        {
            if(degree >= -180 && degree <-135){
                return Vector2.left;   }
            else if(degree >= -135 && degree <-45){
                return Vector2.down;    }
            else if(degree >= -45 && degree < 45){
                return Vector2.right;    }
            else if(degree >= 45 && degree < 135){
                return Vector2.up;    }
            else {
                return Vector2.left;
            }
        }

        // public

        // public static Vector2 CalcDirection(Vector2 source, Vector2 target){


        // }

        public static bool CheckInTargetSquare(Vector3 sourcePos, Vector3 targetPos){
            /*
            targetPosの基準は1マスの中心座標とする
            */
            if( (sourcePos.x < (targetPos.x + 0.5f) && sourcePos.x > (targetPos.x - 0.5f)) &&
            (sourcePos.y < (targetPos.y + 0.5f) && sourcePos.y > (targetPos.y - 0.5f)) ){
                return true;
            }
            return false;

        }

        public static bool CheckInRectangle(Vector3 sourcePos, Vector2 targetPosMin, Vector2 targetPosMax){
            /*
            例）Playerが特定の範囲に侵入した時に敵がActiveになる
            */
            if( ((sourcePos.x > targetPosMin.x) && (sourcePos.x < targetPosMax.x)) && 
                ((sourcePos.y > targetPosMin.y) && (sourcePos.y < targetPosMax.y)) ){
                return true;
            }
            return false;
            // if( (sourcePos.x < (targetPos.x + 0.5f) && sourcePos.x > (targetPos.x - 0.5f)) &&
            // (sourcePos.y < (targetPos.y + 0.5f) && sourcePos.y > (targetPos.y - 0.5f)) ){
            //     return true;
            // }
            // return false;

        }


        public static bool CheckIfBack(Vector2 direction, Vector3 sourcePos, Vector3 targetPos){
            if(direction == Vector2.up){
                if(sourcePos.y >= targetPos.y){
                    return true;
                }
                return false;
            } else if(direction == Vector2.down){
                if(sourcePos.y <= targetPos.y){
                    return true;
                }
                return false;
            } else if(direction == Vector2.right){
                if(sourcePos.x >= targetPos.x){
                    return true;
                }
                return false;
            } else if(direction == Vector2.left){
                if(sourcePos.x <= targetPos.x){
                    return true;
                }
                return false;
            } else{
                //do nothing
                Debug.Log("<color=red>GameUtils.CheckIfBack(): Anomaly Sequence. currentDirerction="+direction + "</color>");
                return false;
                }
        }
        public static bool IsPointInsidePolygon(Vector2 point, List<Vector2> centerCoordinates)
        {
            foreach (Vector2 center in centerCoordinates)
            {
                float halfSize = 0.5f;
                float[] pointsX = { center.x - halfSize, center.x + halfSize, center.x + halfSize, center.x - halfSize };
                float[] pointsY = { center.y + halfSize, center.y + halfSize, center.y - halfSize, center.y - halfSize };

                if (IsPointInsideRectangle(point, pointsX, pointsY))
                {
                    return true;
                }
            }

            return false;
        }
        public static bool IsPointInsideRectangle(Vector2 point, float[] pointsX, float[] pointsY)
        {
            int count = 0;

            for (int i = 0, j = 3; i < 4; j = i++)
            {
                if (((pointsY[i] > point.y) != (pointsY[j] > point.y)) &&
                    (point.x < (pointsX[j] - pointsX[i]) * (point.y - pointsY[i]) / (pointsY[j] - pointsY[i]) + pointsX[i]))
                {
                    count++;
                }
            }

            return (count % 2) == 1;
        }

        // Animator GetFloat()
        public static Vector3 GetDirection( float x, float y )
        {
            // 指定された角度（ 0 ～ 360 ）をベクトルに変換して返す
            return new Vector2( x, y );
        }
        // Physics
        public static Vector3 GetDirection( float angle )
        {
            // 指定された角度（ 0 ～ 360 ）をベクトルに変換して返す
            return new Vector3
            (
                Mathf.Cos( angle * Mathf.Deg2Rad ),
                Mathf.Sin( angle * Mathf.Deg2Rad ),
                0
            );
        }

        public static void Adjust3DSoundAjustedBySelf(AudioSource audioSource, Vector3 targetPos, Vector3 sourcePos, float seVolume, float attnuationRate=1f){
            float distX = targetPos.x - sourcePos.x;
            float distY = targetPos.y - sourcePos.y;
            float distXY = distX * distX + distY * distY;
            float dist = Vector2.Distance(targetPos, sourcePos);
            /* 距離減衰 */
            // audioSouce.volume = 1 - x
            // x = log10(distXY)
            // 0 < x < 1 == log10(10)
            // 0 < distXY < 10(max)

            // audioSource.volume = 1.0f / distXY; // 0.0f - 1.0f

            if(dist <= 1){
                audioSource.volume = 1f;
            }
            else{
                /* Linear Transformation
                    - y=ax+b
                    // 255 -> 1
                    // 1   -> 10
                    1  = 255a + b
                    10 =   1a + b
                    // log10(x)
                    1  -> 0
                    10 -> 1
                    ...
                    // 0 -> 0.2
                    // 1 -> 1
                    1: 0.2 = 0a + b
                    2: 1   = 1a + b 
                */
                float inclination = -0.3f/56.25f; //線形変換の傾き=a
                float section = 1f + (0.3f / 56.25f);  //線形変換の切片=b                
                // 距離7.5マスで0.7は聞こえるぐらいに調整する。
                float linearTransformed = distXY * inclination + section;
                if(linearTransformed < 0.7f) linearTransformed = 0.7f;
                if(linearTransformed > 1f) linearTransformed = 1f;
                audioSource.volume = seVolume*linearTransformed;
                // Debug.Log(distX+", "+distY+", "+distXY+", : "+linearTransformed);
                // Debug.Log(audioSource.volume);
            }
            // audioSource.volume *= seVolume;
            /* stereo pan */
            float sRad = Mathf.Atan2(distY, distX);
            float sDeg = sRad * Mathf.Rad2Deg + 180f;

            // float y1 = sDeg/90f - 1f; // y=2x/180-1
            // float y2 = -sDeg/90f + 3f; // y=2x/180-1
            // audioSource.panStereo = 0.0f; // -1.0f - 1.0fs
            if(sDeg > 360){sDeg -= 360f;}
            if(sDeg < 180)
            {
                float y1 = sDeg/90f - 1f; // y=2x/180-1
                audioSource.panStereo = y1; // -1.0f - 1.0fs
            }
            else
            {
                float y2 = -sDeg/90f + 3f; // y=2x/180-1
                audioSource.panStereo = y2; // -1.0f - 1.0fs
            }
        }

        public static void Adjust3DSoundAjustedStage8(AudioSource audioSource, Vector3 targetPos, Vector3 sourcePos, float seVolume, float attnuationRate=1f){
            float distX = targetPos.x - sourcePos.x;
            float distY = targetPos.y - sourcePos.y;
            float distXY = distX * distX + distY * distY;
            float dist = Vector2.Distance(targetPos, sourcePos);
            /* 距離減衰 */
            // audioSouce.volume = 1 - x
            // x = log10(distXY)
            // 0 < x < 1 == log10(10)
            // 0 < distXY < 10(max)

            // audioSource.volume = 1.0f / distXY; // 0.0f - 1.0f

            if(dist <= 1){
                audioSource.volume = 1f;
            }
            else{
                /* Linear Transformation
                    - y=ax+b
                    // 255 -> 1
                    // 1   -> 10
                    1  = 255a + b
                    10 =   1a + b
                    // log10(x)
                    1  -> 0
                    10 -> 1
                    ...
                    // 0 -> 0.2
                    // 1 -> 1
                    1: 0.2 = 0a + b
                    2: 1   = 1a + b 
                */
                float inclination = -0.3f/56.25f; //線形変換の傾き=a
                float section = 1f + (0.3f / 56.25f);  //線形変換の切片=b                
                // 距離7.5マスで0.7は聞こえるぐらいに調整する。
                float linearTransformed = distXY * inclination + section;
                // if(linearTransformed < 0.7f) linearTransformed = 0.7f;
                // if(linearTransformed < 0.7f) linearTransformed = Mathf.Log10(linearTransformed);
                if(linearTransformed > 1f) linearTransformed = 1f;
                audioSource.volume = seVolume*linearTransformed;
                // Debug.Log(distX+", "+distY+", "+distXY+", : "+linearTransformed);
                // Debug.Log(audioSource.volume);
            }
            // audioSource.volume *= seVolume;
            /* stereo pan */
            float sRad = Mathf.Atan2(distY, distX);
            float sDeg = sRad * Mathf.Rad2Deg + 180f;

            // float y1 = sDeg/90f - 1f; // y=2x/180-1
            // float y2 = -sDeg/90f + 3f; // y=2x/180-1
            // audioSource.panStereo = 0.0f; // -1.0f - 1.0fs
            if(sDeg > 360){sDeg -= 360f;}
            if(sDeg < 180)
            {
                float y1 = sDeg/90f - 1f; // y=2x/180-1
                audioSource.panStereo = y1; // -1.0f - 1.0fs
            }
            else
            {
                float y2 = -sDeg/90f + 3f; // y=2x/180-1
                audioSource.panStereo = y2; // -1.0f - 1.0fs
            }
        }

        public static void Adjust3DSoundAjustedBySelfLog10(AudioSource audioSource, Vector3 targetPos, Vector3 sourcePos, float seVolume, float attnuationRate=1f){
            float distX = targetPos.x - sourcePos.x;
            float distY = targetPos.y - sourcePos.y;
            float distXY = distX * distX + distY * distY;
            float dist = Vector2.Distance(targetPos, sourcePos);
            /* 距離減衰 */
            // audioSouce.volume = 1 - x
            // x = log10(distXY)
            // 0 < x < 1 == log10(10)
            // 0 < distXY < 10(max)

            // audioSource.volume = 1.0f / distXY; // 0.0f - 1.0f

            if(dist <= 1){
                audioSource.volume = 1f;
            }
            else{
                /* Linear Transformation
                    - y=ax+b
                    // 255 -> 1
                    // 1   -> 10
                    1  = 255a + b
                    10 =   1a + b
                    // log10(x)
                    1  -> 0
                    10 -> 1
                    ...
                    // 0 -> 0.2
                    // 1 -> 1
                    1: 0.2 = 0a + b
                    2: 1   = 1a + b 
                */
                float inclination = -9f/55f; //線形変換の傾き=a
                float section = 10f + (9f / 55f);  //線形変換の切片=b                
                // 距離15マスで0.2は聞こえるぐらいに調整する。
                float linearTransformed = distXY * inclination + section;
                Debug.Log(linearTransformed);
                if(linearTransformed < 1f) linearTransformed = 1f;
                if(linearTransformed > 10f) linearTransformed = 10f;
                linearTransformed = Mathf.Log10(linearTransformed);
                linearTransformed = 0.8f*linearTransformed + 0.2f;
                if(linearTransformed < 0.2f) linearTransformed = 0.2f;
                if(linearTransformed > 1f) linearTransformed = 1f;
                audioSource.volume = seVolume*linearTransformed;
                Debug.Log(distX+", "+distY+", "+distXY+", : "+linearTransformed);
                Debug.Log(audioSource.volume);
                // if(audioSource.volume < 0) audioSource.volume = 0;
            }
            // audioSource.volume *= seVolume;
            /* stereo pan */
            float sRad = Mathf.Atan2(distY, distX);
            float sDeg = sRad * Mathf.Rad2Deg + 180f;

            // float y1 = sDeg/90f - 1f; // y=2x/180-1
            // float y2 = -sDeg/90f + 3f; // y=2x/180-1
            // audioSource.panStereo = 0.0f; // -1.0f - 1.0fs
            if(sDeg > 360){sDeg -= 360f;}
            if(sDeg < 180)
            {
                float y1 = sDeg/90f - 1f; // y=2x/180-1
                audioSource.panStereo = y1; // -1.0f - 1.0fs
            }
            else
            {
                float y2 = -sDeg/90f + 3f; // y=2x/180-1
                audioSource.panStereo = y2; // -1.0f - 1.0fs
            }
        }        

        // Audio
        public static void Adjust3DSound(AudioSource audioSource, Vector3 targetPos, Vector3 sourcePos, float seVolume, float attnuationRate=1f){
            /* Using By 2023/09/11(コミティアまで) */
            float distX = targetPos.x - sourcePos.x;
            float distY = targetPos.y - sourcePos.y;
            float distXY = distX * distX + distY * distY;
            /* 距離減衰 */
            // audioSouce.volume = 1 - x
            // x = log10(distXY)
            // 0 < x < 1 == log10(10)
            // 0 < distXY < 10(max)

            // audioSource.volume = 1.0f / distXY; // 0.0f - 1.0f

            if(distXY <= 1){
                audioSource.volume = 1f;
            }
            else{
                // Debug.Log((Mathf.Log10(distXY) / 2*Mathf.Log10(maxDistance)));
                // Debug.Log(Mathf.Log10(distXY));
                // Debug.Log(1f - (0.5f*Mathf.Log10(distXY))*attnuationRate);

                // audioSource.volume = 1f - (Mathf.Log10(distXY) / 2*Mathf.Log10(maxDistance));
                
                // 距離14マスで0.2は聞こえるぐらいに調整する。
                audioSource.volume = 1f - (0.5f*Mathf.Log10(distXY))*attnuationRate;
                if(audioSource.volume < 0) audioSource.volume = 0;
            }
            // audioSource.volume *= seVolume;
            /* stereo pan */
            float sRad = Mathf.Atan2(distY, distX);
            float sDeg = sRad * Mathf.Rad2Deg + 180f;

            // float y1 = sDeg/90f - 1f; // y=2x/180-1
            // float y2 = -sDeg/90f + 3f; // y=2x/180-1
            // audioSource.panStereo = 0.0f; // -1.0f - 1.0fs
            if(sDeg > 360){sDeg -= 360f;}
            if(sDeg < 180)
            {
                float y1 = sDeg/90f - 1f; // y=2x/180-1
                audioSource.panStereo = y1; // -1.0f - 1.0fs
            }
            else
            {
                float y2 = -sDeg/90f + 3f; // y=2x/180-1
                audioSource.panStereo = y2; // -1.0f - 1.0fs
            }
        }

        public static void Adjust3DSoundOld(AudioSource audioSource, Vector3 targetPos, Vector3 sourcePos){
            float distX = targetPos.x - sourcePos.x;
            float distY = targetPos.y - sourcePos.y;
            float distXY = distX * distX + distY * distY;

            audioSource.volume = 1.0f / distXY; // 0.0f - 1.0f
            /**********
            // 20log10(15*15)=47.043
            // 20log10(20*20)=52.041
            // Debug.Log(1f - 20f*Mathf.Log10(distXY)/48f);
            plyaer.moveDirectでFPS的な立体感を付与
            ex: float sDeg = sRad * Mathf.Rad2Deg + 180f + player.moveDirect;
            ***********/
            float sRad = Mathf.Atan2(distY, distX);
            // float sDeg = sRad * Mathf.Rad2Deg + 180f + player.moveDirect;
            float sDeg = sRad * Mathf.Rad2Deg + 180f;
            float soundAttenuation = 1f - 20f*Mathf.Log10(distXY)/47f;
            if(soundAttenuation >= 1.0f)
            {
                audioSource.volume = 1.0f;
            }
            else
            {
                audioSource.volume = soundAttenuation;
            }

            // float y1 = sDeg/90f - 1f; // y=2x/180-1
            // float y2 = -sDeg/90f + 3f; // y=2x/180-1
            // audioSource.panStereo = 0.0f; // -1.0f - 1.0fs
            if(sDeg > 360){sDeg -= 360f;}
            if(sDeg < 180)
            {
                float y1 = sDeg/90f - 1f; // y=2x/180-1
                audioSource.panStereo = y1; // -1.0f - 1.0fs
            }
            else
            {
                float y2 = -sDeg/90f + 3f; // y=2x/180-1
                audioSource.panStereo = y2; // -1.0f - 1.0fs
            }
        }

        /// <summary>
        /// 指定した小数点の桁数になるように、１つ下の値を四捨五入した値を戻す
        /// </summary>
        /// <param name="value">計算する値</param>
        /// <param name="digitsNum">残したい小数点の桁数(この１つ下の値を四捨五入する)</param>
        /// <returns></returns>
        public static float CalculateRoundHalfUp(float value, int digitsNum) {
            return float.Parse(value.ToString("F" + digitsNum.ToString()));
        }

    ///【機能】 ボタン状態による色変更
    ///【第一引数】色を変更したいボタン
    ///【第二引数】変更したい色（new Color32(byte a,byte b,byte c,byte d)) 
    ///【第三引数】色を変更したい状態（0:normalColor 1:highlightedColor 2:pressedColor 3:selectedColor 4:disabledColor）
        public static void ButtonStateColorChange(Button button, Color32 color, int changeState)
        {
            ColorBlock colorblock = button.colors;
            switch (changeState)
            {
                case 0://normalColor
                    colorblock.normalColor = color;
                    break;
                case 1://highlightedColor
                    colorblock.highlightedColor = color;
                    break;
                case 2://pressedColor
                    colorblock.pressedColor = color;
                    break;
                case 3://selectedColor
                    colorblock.selectedColor = color;
                    break;
                case 4://disabledColor
                    colorblock.disabledColor = color;
                    break;
            }
            button.colors = colorblock;
        }

        public static void TMPDropdownStateColorChange(TMP_Dropdown dropdown, Color32 color, int changeState)
        {
            ColorBlock colorblock = dropdown.colors;
            switch (changeState)
            {
                case 0://normalColor
                    colorblock.normalColor = color;
                    break;
                case 1://highlightedColor
                    colorblock.highlightedColor = color;
                    break;
                case 2://pressedColor
                    colorblock.pressedColor = color;
                    break;
                case 3://selectedColor
                    colorblock.selectedColor = color;
                    break;
                case 4://disabledColor
                    colorblock.disabledColor = color;
                    break;
            }
            dropdown.colors = colorblock;
        }


        /* Save/Load */
        public static string LoadSaveLoadContentText(int saveNum){
            string filename= "savedata"+saveNum;
            if(System.IO.File.Exists(Path.Combine(Application.persistentDataPath, filename)))
            {
                // binarySaveLoad.IsSimpleEncryption = true;
                SaveData loaddata;
                binarySaveLoad.eResult eresult = binarySaveLoad.Load(filename, out loaddata);

                if(eresult == binarySaveLoad.eResult.Success){
                    // Debug.Log("Load Success");
                    return loaddata.saveLoadContentText;
                } else {
                    // Debug.Log("Load Fault");
                }
            }
            else{
                // Debug.Log("Not Found FilePath");
            }

            return "NO DATA";
        }

    }

    public static class FileUtils{

        private static List<string> getColumn(string text, int startPos, out int endPos) {
            var row = new List<string>();

            int elemStart = startPos;
            int i = startPos;
            bool isContinue = true;
            while(isContinue) {
                switch (text[i]) {
                    case '"':
                        ++elemStart;
                        // 対応する " まで読み込む
                        while(++i < text.Length) {
                            if(text[i] == '"') {
                                break;
                            }
                        }
                        break;
                    case '\n':
                        isContinue = false;
                        goto case ',';
                    case ',':
                        // クォート時の文字列の長さの調整 フォールスルーがあるため改行もチェック
                        var offset = 1;
                        while(text[i - offset] == '"' || text[i-offset] == '\r' || text[i-offset] == '\n') {
                            ++offset;
                        }
                        row.Add( text.Substring(elemStart, i - elemStart - offset + 1) );
                        elemStart = i + 1;
                        break;
                }
                ++i;
            }

            endPos = i;
            return row;
        }
        // Resources フォルダから読み込む場合はこちらを使う
        public static List<List<string>> LoadFromResources(string path) {
            var ta = Resources.Load<TextAsset>(path);
            if (ta == null) {
                throw new System.Exception("CSV ファイル：" + path + "が見つかりません．");
            }

            List<List<string>> columns = new List<List<string>>();
            using (var sr = new System.IO.StringReader(ta.text)) {
                var text = sr.ReadToEnd();

                for (int i = 0; i < text.Length;) {
                    columns.Add(getColumn(text, i, out i));
                }
            }

            return columns;
        }

    }
}
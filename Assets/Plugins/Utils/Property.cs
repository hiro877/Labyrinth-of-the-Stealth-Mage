using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/*
Scripting Define Symbols
- ENABLE_DEBUG_PANEL
- TRIAL_VERSION
- DISTRIBUTION_VERSION
- PRODUCT_VERSION
*/

namespace Hiro877.Utils {
    // public static class ShaderProperty{
    //     public static readonly int Color = Shader.PropertyToID("_Color");
    // }
    public static class ProductProperty
    {
        public static readonly string CheckPointScene = "";
        public static readonly string TitleScene = "TitleScene";
#if PRODUCT_VERSION
        // public static readonly string CheckPointScene = "CheckPointProduct";
        public static readonly string CheckPointScene = "Map";
#endif
#if TRIAL_VERSION
        // public static readonly string CheckPointScene = "CheckPointTrial";
        public static readonly string CheckPointScene = "CheckPointTrial_TypeA";
#endif
#if DISTRIBUTION_VERSION
        public static readonly string CheckPointScene = "CheckPoint";
#endif
    }
    public static class AnimationProperty{
        /* Common */
        public static readonly int Idle = Animator.StringToHash("Idle");
        
        /* Stage3 */
        public static readonly int[] Enemy3Moving_L = new int [] {  Animator.StringToHash("Enemy3Moving_L1"), 
                                                                    Animator.StringToHash("Enemy3Moving_L2"), 
                                                                    Animator.StringToHash("Enemy3Moving_L3") };
        public static readonly int[] Enemy3Moving_R = new int [] {  Animator.StringToHash("Enemy3Moving_R1"), 
                                                                    Animator.StringToHash("Enemy3Moving_R2"), 
                                                                    Animator.StringToHash("Enemy3Moving_R3") };
        public static readonly int[] Enemy3Moving_LR = new int [] {  Animator.StringToHash("Enemy3Moving_LR1"), 
                                                                     Animator.StringToHash("Enemy3Moving_LR2"), 
                                                                     Animator.StringToHash("Enemy3Moving_LR3") };
        public static readonly int[] Enemy3Moving_RL = new int [] {  Animator.StringToHash("Enemy3Moving_RL1"), 
                                                                     Animator.StringToHash("Enemy3Moving_RL2"), 
                                                                     Animator.StringToHash("Enemy3Moving_RL3") };
        
        // public static readonly int Enemy3Moving_L2 = Animator.StringToHash("Enemy3Moving_L2");
        // public static readonly int Enemy3Moving_L3 = Animator.StringToHash("Enemy3Moving_L3");
        // public static readonly int Enemy3Moving_R1 = Animator.StringToHash("Enemy3Moving_R1");
        // public static readonly int Enemy3Moving_R2 = Animator.StringToHash("Enemy3Moving_R2");
        // public static readonly int Enemy3Moving_R3 = Animator.StringToHash("Enemy3Moving_R3");
        // public static readonly int Enemy3Moving_L1 = Animator.StringToHash("Enemy3Moving_L1");
        // public static readonly int Enemy3Moving_L1 = Animator.StringToHash("Enemy3Moving_L1");
        // public static readonly int Enemy3Moving_L1 = Animator.StringToHash("Enemy3Moving_L1");
        // public static readonly int Enemy3Moving_L1 = Animator.StringToHash("Enemy3Moving_L1");
        // public static readonly int Enemy3Moving_L1 = Animator.StringToHash("Enemy3Moving_L1");
        // public static readonly int Enemy3Moving_L1 = Animator.StringToHash("Enemy3Moving_L1");
        // public static readonly int Enemy3Moving_L1 = Animator.StringToHash("Enemy3Moving_L1");

    }
    public static class ControllerProperty{
        /// <summary>
        /// 決定ボタン。
        /// Xbox: A / PlayStation: Cross 相当。
        /// </summary>
        public static bool ActionPressedThisFrame()
        {
            return Gamepad.current != null &&
                   Gamepad.current.buttonSouth.wasPressedThisFrame;
        }

        /// <summary>
        /// キャンセルボタン。
        /// Xbox: B / PlayStation: Circle 相当。
        /// </summary>
        public static bool CancelPressedThisFrame()
        {
            return Gamepad.current != null &&
                   Gamepad.current.buttonEast.wasPressedThisFrame;
        }

        /// <summary>
        /// メニュー / Options / Start 相当。
        /// </summary>
        public static bool OptionPressedThisFrame()
        {
            return Gamepad.current != null &&
                   Gamepad.current.startButton.wasPressedThisFrame;
        }

        /// <summary>
        /// View / Select / Share 相当。
        /// 必要な場面だけ使用してください。
        /// </summary>
        public static bool SelectPressedThisFrame()
        {
            return Gamepad.current != null &&
                   Gamepad.current.selectButton.wasPressedThisFrame;
        }
    }
}

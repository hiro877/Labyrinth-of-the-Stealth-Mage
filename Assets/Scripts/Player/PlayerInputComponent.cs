using UnityEngine;
using UnityEngine.InputSystem;

class PlayerInputComponent : InputComponent
{
    private Joystick joystick;
    private bool isJoystick = false;
    // private bool isLeftShift = false;
    private bool isRunSwitch = true;
    private Vector3 currentInputVec = Vector3.zero;
    private Vector3 previousInputVec = Vector3.zero;

    public PlayerInputComponent(Joystick joystick){
        this.joystick = joystick;
    }

    public override void Update(Player player) {
        // Virtual Joystick input is used first for mobile/touch UI.
        player.inputVec = joystick != null ? joystick.Direction : Vector2.zero;

        // If the virtual joystick is not being used, read keyboard/gamepad with the new Input System.
        if (player.inputVec == Vector2.zero)
        {
            isJoystick = false;

            player.inputVec = ReadMoveInputFromInputSystem();
            player.inputVec = FixTo4Direction(StickToDPad(player.inputVec.normalized));

            /* 歩く、走る機能を搭載する可能性があるため残す */
            // if(IsRunTogglePressed()){
            //     isRunSwitch = !isRunSwitch;
            // }
            /************************************************/
            return;
        }

        isJoystick = true;
        player.inputVec = CalcInputDpad(player.inputVec);
        Debug.Log(player.inputVec);
        return;
    }

    public override void FixedUpdate(Player player, Rigidbody2D rb2D){
        if(player.inputVec == Vector2.zero){
            rb2D.linearVelocity = Vector2.zero;
            return;
        }
        // previousInputVec = currentInputVec;
        currentInputVec = player.inputVec;
        // Debug.Log("isJoystick: "+isJoystick);
        if(isJoystick){
            /* ControlByJoystick */
            // if(player.inputVec.magnitude > 0.6f){
            //     player.isRunning = true;
            //     // rb2D.velocity = player.inputVec.normalized * player.runSpeed;
            //     rb2D.velocity = CalcInput(player.inputVec) * player.runSpeed;
            // }
            // else if(player.inputVec.magnitude > 0.3f){
            //     player.isRunning = true;
            //     // rb2D.velocity = player.inputVec.normalized * player.walkSpeed;
            //     rb2D.velocity = CalcInput(player.inputVec) * player.runSpeed;
            // }
            // else{
            //     player.isRunning = false;
            //     //do nothing
            //     // rb2D.velocity = player.inputVec.normalized * player.walkSpeed;
            //     rb2D.velocity = Vector2.zero;
            //     player.InputVecZero();
            // }
            /* ↑ ~2023/09/15 8directino */


            /* ControlByJoystick */
            // Debug.Log(player.inputVec.magnitude);
            if(player.inputVec.magnitude > 0.3f){
                player.isRunning = true;
                // rb2D.velocity = CalcInputDpad(player.inputVec) * player.runSpeed;
                rb2D.linearVelocity = player.inputVec * player.runSpeed;
            }
            else{
                player.isRunning = false;
                rb2D.linearVelocity = Vector2.zero;
                player.InputVecZero();
            }

        }
        else {
            /* ControlByArrow */
            // if(isLeftShift){
                //歩く用
            //     player.isRunning = false;
            //     if(VerifyInputVec()){
            //         rb2D.velocity = player.inputVec.normalized * player.walkSpeed;
            //     } else {
            //         rb2D.velocity = Vector3.zero;
            //     }
            //     return;
            // }
            if(isRunSwitch){
                player.isRunning = true;
                // Debug.Log(player.inputVec);
                if(VerifyInputVec()){
                    // rb2D.velocity = player.inputVec.normalized * player.runSpeed;    //SAVE: 斜め移動有の処理
                    rb2D.linearVelocity = player.inputVec * player.runSpeed;
                } else {
                    rb2D.linearVelocity = Vector3.zero;
                }
            }
            else{
                player.isRunning = false;
                if(VerifyInputVec()){
                    // rb2D.velocity = player.inputVec.normalized * player.walkSpeed;   //SAVE: 斜め移動有の処理
                    rb2D.linearVelocity = player.inputVec * player.runSpeed;
                } else {
                    rb2D.linearVelocity = Vector3.zero;
                }
            }
        }

    }

    public override void OnCollisionEnter2D(Vector3 inputVec){
        previousInputVec = inputVec;
    }

    public override void OnCollisionExit2D(){
        previousInputVec = Vector3.zero;
    }

    private Vector2 ReadMoveInputFromInputSystem()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
            {
                input.x -= 1f;
            }

            if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
            {
                input.x += 1f;
            }

            if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed)
            {
                input.y -= 1f;
            }

            if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed)
            {
                input.y += 1f;
            }
        }

        if (Gamepad.current != null)
        {
            Vector2 stickInput = Gamepad.current.leftStick.ReadValue();
            Vector2 dpadInput = Gamepad.current.dpad.ReadValue();

            if (stickInput.sqrMagnitude > 0.01f)
            {
                input += stickInput;
            }

            if (dpadInput.sqrMagnitude > 0.01f)
            {
                input += dpadInput;
            }
        }

        return Vector2.ClampMagnitude(input, 1f);
    }

    private bool IsRunTogglePressed()
    {
        return Keyboard.current != null &&
               Keyboard.current.leftCtrlKey.wasReleasedThisFrame;
    }

    private Vector2 CalcInput(Vector2 inputVec){
        float rad = Mathf.Atan2(inputVec.y, inputVec.x);
        float deg = rad * Mathf.Rad2Deg;
        // Debug.Log(deg);
        // Debug.Log(Mathf.Atan2(0, 1) * Mathf.Rad2Deg);   // output: 0
        // Debug.Log(Mathf.Atan2(1, 0) * Mathf.Rad2Deg);   // output: 90
        // Debug.Log(Mathf.Atan2(0, -1) * Mathf.Rad2Deg);  // output: 180
        // Debug.Log(Mathf.Atan2(-1, 0) * Mathf.Rad2Deg);  // output: -90
        if(-180f < deg && deg <= -168.75f)inputVec = new Vector2(-1, 0);
        else if(-146.25f < deg && deg <= -123.75f)inputVec = new Vector2(-0.71f, -0.71f);
        else if(-101.25f < deg && deg <= -88.75f)inputVec = new Vector2(0, -1);
        else if(-56.25f < deg && deg <= -33.75f)inputVec = new Vector2(0.71f, -0.71f);
        else if(-11.25f < deg && deg <= -11.25f)inputVec = new Vector2(1, 0);
        else if(33.75f < deg && deg <= 56.25f)inputVec = new Vector2(0.71f, 0.71f);
        else if(78.75f < deg && deg <= 101.25f)inputVec = new Vector2(0, 1);
        else if(123.75f < deg && deg <= 146.25f)inputVec = new Vector2(-0.71f, 0.71f);
        else if(168.75f < deg && deg <= 180f)inputVec = new Vector2(-1, 0);
        else {
            // do nothing
        }

        // if(inputVec.x != 0){
        //     inputVec.x = inputVec.x > 0 ? 1 : -1;
        // }
        // if(inputVec.y != 0){
        //     inputVec.y = inputVec.y > 0 ? 1 : -1;
        // }
        

        return inputVec;
    }

    private Vector2 CalcInputDpad(Vector2 inputVec){
        float rad = Mathf.Atan2(inputVec.y, inputVec.x);
        float deg = rad * Mathf.Rad2Deg;
        // Debug.Log(deg);
        // Debug.Log(Mathf.Atan2(0, 1) * Mathf.Rad2Deg);   // output: 0
        // Debug.Log(Mathf.Atan2(1, 0) * Mathf.Rad2Deg);   // output: 90
        // Debug.Log(Mathf.Atan2(0, -1) * Mathf.Rad2Deg);  // output: 180
        // Debug.Log(Mathf.Atan2(-1, 0) * Mathf.Rad2Deg);  // output: -90
        if(-180f < deg && deg <= -135f)inputVec = new Vector2(-1, 0);
        else if(-135f < deg && deg <= -45f)inputVec = new Vector2(0, -1);
        else if(-45f < deg && deg <= 45f)inputVec = new Vector2(1, 0);
        else if(45f < deg && deg <= 135f)inputVec = new Vector2(0, 1);
        else if(135f < deg && deg <= 180f)inputVec = new Vector2(-1, 0);
        else {
            // do nothing
            inputVec = Vector2.zero;
        }

        // if(inputVec.x != 0){
        //     inputVec.x = inputVec.x > 0 ? 1 : -1;
        // }
        // if(inputVec.y != 0){
        //     inputVec.y = inputVec.y > 0 ? 1 : -1;
        // }
        

        return inputVec;
    }

    private Vector2 StickToDPad(Vector2 inputVec){
        Vector2 dPad=Vector2.zero;
        if(inputVec.x <= -0.5f) dPad.x = -1f;
        else if(inputVec.x >= 0.5f) dPad.x = 1f;
        else dPad.x = 0;

        if(inputVec.y <= -0.5f) dPad.y = -1f;
        else if(inputVec.y >= 0.5f) dPad.y = 1f;
        else dPad.y = 0;

        return dPad;
    }

    private Vector2 FixTo4Direction(Vector2 inputVec){
        if(inputVec.x < 0){
            return Vector2.left;
        }
        if(inputVec.x > 0){
            return Vector2.right;
        }
        if(inputVec.y < 0){
            return Vector2.down;
        }
        if(inputVec.y > 0){
            return Vector2.up;
        }
        return Vector2.zero;
    }


    protected override bool VerifyInputVec(){
        // Debug.Log("PlayerInputComponent: OnCollisionEnter2DInner");
        // Debug.Log("PlayerInputComponent: "+previousInputVec+", "+ currentInputVec);
        if(previousInputVec.x > 0 && previousInputVec.y > 0){    //右上
            if(currentInputVec.x == 0 && currentInputVec.y < 0){        //下
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y == 0){        //左
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y < 0){         //左下
                return true;
            }
        }
        else if(previousInputVec.x > 0 && previousInputVec.y < 0){//右下
            if(currentInputVec.x == 0 && currentInputVec.y > 0){        //上
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y == 0){        //左
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y > 0){         //左上
                return true;
            }
        }
        else if(previousInputVec.x < 0 && previousInputVec.y > 0){//左上
            if(currentInputVec.x == 0 && currentInputVec.y < 0){        //下
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y == 0){        //右
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y < 0){         //右下
                return true;
            }
        }
        else if(previousInputVec.x < 0 && previousInputVec.y < 0){//左下
            if(currentInputVec.x == 0 && currentInputVec.y > 0){        //上
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y == 0){        //右
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y > 0){         //右上
                return true;
            }
        }

        else if(previousInputVec.x == 0 && previousInputVec.y > 0){//上
            if(currentInputVec.x == 0 && currentInputVec.y < 0){        //下
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y == 0){        //右
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y == 0){        //左
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y < 0){         //右下
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y < 0){         //左下
                return true;
            }
        }
        else if(previousInputVec.x == 0 && previousInputVec.y < 0){//下
            if(currentInputVec.x == 0 && currentInputVec.y > 0){        //上
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y == 0){        //右
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y == 0){        //左
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y > 0){         //右上
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y > 0){         //左上
                return true;
            }
        }
        else if(previousInputVec.x > 0 && previousInputVec.y == 0){//右
            if(currentInputVec.x == 0 && currentInputVec.y > 0){        //上
                return true;
            }
            if(currentInputVec.x == 0 && currentInputVec.y < 0){        //下
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y == 0){        //左
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y > 0){         //左上
                return true;
            }
            if(currentInputVec.x < 0 && currentInputVec.y < 0){         //左下
                return true;
            }
        }
        else if(previousInputVec.x > 0 && previousInputVec.y == 0){//左
            if(currentInputVec.x == 0 && currentInputVec.y > 0){        //上
                return true;
            }
            if(currentInputVec.x == 0 && currentInputVec.y < 0){        //下
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y == 0){        //右
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y > 0){         //右上
                return true;
            }
            if(currentInputVec.x > 0 && currentInputVec.y < 0){         //右下
                return true;
            }
        }
        else{
            return true;
        }
        return false;
    }
}
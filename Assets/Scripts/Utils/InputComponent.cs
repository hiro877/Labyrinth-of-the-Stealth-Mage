using UnityEngine;

public class InputComponent
{
    ~InputComponent(){}
    public virtual void Update(Player player){}
    public virtual void FixedUpdate(Player player, Rigidbody2D rb2D){}
    public virtual void OnCollisionEnter2D(Vector3 inputVec){}
    public virtual void OnCollisionExit2D(){}
    protected virtual bool VerifyInputVec(){return false;}

    protected static string PLATFORM = "";
    protected static string DeviceType = "";

}

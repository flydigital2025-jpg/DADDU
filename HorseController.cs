using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class HorseController : MonoBehaviour {
    public float forwardForce = 5f;
    public float maxSpeed = 12f;
    public float currentSpeed = 0f;
    Rigidbody rb;
    void Awake(){
        rb = GetComponent<Rigidbody>();
        if(rb == null) rb = gameObject.AddComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.mass = 50f;
    }
    void FixedUpdate(){
        float v = Input.GetAxis("Vertical"); // W/S or Up/Down
        Vector3 forward = transform.forward * v * forwardForce;
        rb.AddForce(forward, ForceMode.Force);
        currentSpeed = new Vector3(rb.velocity.x,0,rb.velocity.z).magnitude;
        if(currentSpeed > maxSpeed){
            rb.velocity = rb.velocity.normalized * maxSpeed + new Vector3(0, rb.velocity.y, 0);
        }
    }
}

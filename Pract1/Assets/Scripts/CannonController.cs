using UnityEngine;

public class CannonController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public BalisticCalk balisticCalk;
    public float speed = 75;
    private float muzzleAngle;


    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 movement = new Vector3(horizontal, 0f, vertical);
        transform.Translate(movement * moveSpeed * Time.deltaTime, Space.World);
        AngleInput();
        balisticCalk.SetAngle(muzzleAngle);
    }
    
       void AngleInput()
    {
        if (Input.GetKey(KeyCode.E))
        {
            muzzleAngle += speed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.Q))
        {
            muzzleAngle -= speed * Time.deltaTime;
        }
        muzzleAngle = Mathf.Clamp(muzzleAngle, 5, 85);
    }
}

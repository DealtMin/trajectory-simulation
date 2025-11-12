using System;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class QuaricDrag : MonoBehaviour
{
   private float _radius =0.1f;
   private float _dragCoefficient =0.47f;
   private float _airDencity =1.225f;
   private Vector3 _wind = Vector3.zero;
   private Rigidbody _rigidbody;
   private float _area;

   void Awake()
   {
      _rigidbody = GetComponent<Rigidbody>();
   }

   void FixedUpdate()
   {
      Vector3 vReal = _rigidbody.linearVelocity - _wind;
      float speed = vReal.magnitude;

      Vector3 drag = -0.5f * _airDencity * _dragCoefficient * _area * speed * vReal;
      _rigidbody.AddForce(drag, ForceMode.Force);
   }
   


   public void SetPhysicalParams(float mass, float radius, float dragCoefficient,
      float airDencity, Vector3 wind, Vector3 initialVelocity)
   {
      _rigidbody.mass = mass;
      _rigidbody.useGravity = true;
      _rigidbody.linearVelocity = initialVelocity;
      _rigidbody.linearDamping = 0f;

      _radius = radius;
      _dragCoefficient = dragCoefficient;
      _airDencity = airDencity;
      _wind = wind;
      _area = _radius * _radius * Mathf.PI;

   }
   
   void OnTriggerEnter(Collider other)
    {
        if (other.tag == "foor" | other.tag == "target")
        {
            Destroy(gameObject);
        }
    }
   
}

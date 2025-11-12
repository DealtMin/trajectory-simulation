using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(TrajectoryRender))]
public class BalisticCalk : MonoBehaviour
{
    [SerializeField] private Transform _launchPoint;
    [SerializeField] private float _muzzleVelocity = 20f;

    private float _muzzleAngle = 30f;

    private TrajectoryRender _traectoryRender;
    [SerializeField] private QuaricDrag _shootRound;

    [SerializeField] float minMass = 1f;
    [SerializeField] float maxMass = 5f;
    [SerializeField] float minRadius = 0.1f;
    [SerializeField] float maxRadius = 0.5f;
    public float _mass = 1;
    public float _radius = 0.1f;
    public float _dragCoefficient = 0.47f;
    public float _airDencity = 1.255f;
    public Rigidbody _rigidbody;
    public Vector3 _wind = Vector3.zero;




    void Start()
    {
        _traectoryRender = GetComponent<TrajectoryRender>();
        _mass = UnityEngine.Random.Range(minMass, maxMass);
        _radius = UnityEngine.Random.Range(minRadius, maxRadius);
        Vector3 v0 = CalculateVelocity(_muzzleAngle);
        _traectoryRender.DrawWithAirEuler(_launchPoint.position, v0);
    }

    void Update()
    {
        if (_launchPoint == null) return;

        Vector3 v0 = CalculateVelocity(_muzzleAngle);
        _traectoryRender.DrawWithAirEuler(_launchPoint.position, v0);

        if (Input.GetKeyDown("space"))
            Fire(v0);

    }

    void Fire(Vector3 initialVelocity)
    {

        if (_shootRound == null) return;
        GameObject newShootRound = Instantiate(_shootRound.gameObject, _launchPoint.position, Quaternion.identity);

        QuaricDrag quadricDrag = newShootRound.GetComponent<QuaricDrag>();
        quadricDrag.SetPhysicalParams(_mass, _radius, _dragCoefficient, _airDencity, _wind, initialVelocity);

        _mass = UnityEngine.Random.Range(minMass, maxMass);
        _radius = UnityEngine.Random.Range(minRadius, maxRadius);
    }

    Vector3 CalculateVelocity(float angle)
    {
        float vx = _muzzleVelocity * Mathf.Cos(angle * Mathf.Deg2Rad);
        float vy = _muzzleVelocity * Mathf.Sin(angle * Mathf.Deg2Rad);

        return _launchPoint.forward * vx + _launchPoint.up * vy;


    }

    public void SetAngle(float angle)
    {
        _muzzleAngle = angle;
    }
}

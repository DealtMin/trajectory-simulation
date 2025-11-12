using System;
using UnityEngine;
[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(BalisticCalk))]
public class TrajectoryRender : MonoBehaviour
{
    [Header("Trajectory parameters")]
    [SerializeField] private int _pointCount = 30;
    [SerializeField] private float _lineWidth = 0.15f;
    [SerializeField] private float _timeStep = 0.1f;

    private LineRenderer _lineRenderer;
    private BalisticCalk _balisticCalk;

    private void Awake() => InitializeLineRenderer();


    private void InitializeLineRenderer()
    {
        _balisticCalk = GetComponent<BalisticCalk>();
        _lineRenderer = GetComponent<LineRenderer>();
        _lineRenderer.startWidth = _lineWidth;
        _lineRenderer.useWorldSpace = true;

        _lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
    }

    public void DrawVacum(Vector3 startPosition, Vector3 startVelocity)
    {
        if (_pointCount < 2) _pointCount = 2;

        _lineRenderer.positionCount = _pointCount;

        for (int i = 0; i < _pointCount; i++)
        {
            float t = _timeStep * i;
            Vector3 newPosition = startPosition + t * startVelocity + t * t * Physics.gravity / 2;
            _lineRenderer.SetPosition(i, newPosition);
        }
    }

     public void DrawWithAirEuler(Vector3 startPosition, Vector3 startVelocity)
    {
        Vector3 p = startPosition;
        Vector3 v = startVelocity;
        _lineRenderer.positionCount = _pointCount;
        for (int i = 0; i < _pointCount; i++)
        {
            _lineRenderer.SetPosition(i, p);
            float _area = _balisticCalk._radius * _balisticCalk._radius * Mathf.PI;
            Vector3 vRel = v - _balisticCalk._wind;
            float speed = vRel.magnitude;
            Vector3 drag = speed > 1e-6f ? -0.5f * _balisticCalk._airDencity * _balisticCalk._dragCoefficient * _area * speed * vRel : Vector3.zero;
            Vector3 a = Physics.gravity + drag / _balisticCalk._mass;
            v += a * _timeStep;  
            p += v * _timeStep;  
        }
    }
}

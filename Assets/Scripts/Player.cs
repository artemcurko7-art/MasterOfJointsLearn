using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private Camera _camera;
    [SerializeField] private Rigidbody _pointUp;
    [SerializeField] private Rigidbody _pointDown;
    [SerializeField] private float _force;

    private Raycaster _raycaster;

    private void Awake()
    {
        _raycaster = new Raycaster(_camera, _pointUp, _pointDown, _force);
    }

    private void OnEnable()
    {
        _inputReader.LeftMouseClicked += _raycaster.Raycast;
        _inputReader.RightMouseClicked += _raycaster.ReturnStartingPositionCatapult;
    }

    private void OnDisable()
    {
        _inputReader.LeftMouseClicked -= _raycaster.Raycast;
        _inputReader.RightMouseClicked -= _raycaster.ReturnStartingPositionCatapult;
    }
}

using UnityEngine;

public class Raycaster
{
    private readonly Camera _camera;
    private readonly Rigidbody _pointUp;
    private readonly Rigidbody _pointDown;
    private readonly float _force;

    private Projectile _projectile;
    private Catapult _catapult;
    private bool _isCocked;

    public Raycaster(Camera camera, Rigidbody pointUp, Rigidbody pointDown, float force)
    {
        _camera = camera; 
        _pointUp = pointUp;
        _pointDown = pointDown;
        _force = force;
    }
    public void Raycast()
    {
        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out var hit))
        {
            if (hit.collider.TryGetComponent<Swing>(out Swing swing))
            {
                swing.Rigidbody.AddForce(Vector3.right * _force);
            }

            if (hit.collider.TryGetComponent<Catapult>(out Catapult catapult))
            {
                if (_isCocked == false)
                {
                    _catapult = catapult;
                    _catapult.SpringJoint.connectedBody = _pointUp;

                    if (_projectile != null)
                        _projectile.DisableKinematic();

                    _isCocked = true;
                }
            }
        }
    }

    public void ReturnStartingPositionCatapult()
    {
        if (_isCocked)
        {
            _catapult.SpringJoint.connectedBody = _pointDown;
            _projectile = _catapult.CreateProjectile();
            _isCocked = false;
        }
    }
}

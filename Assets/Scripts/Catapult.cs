using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpringJoint))]
public class Catapult : MonoBehaviour
{
    [SerializeField] private Projectile _projectile;
    [SerializeField] private Transform _spawnPointProjectile;

    public SpringJoint SpringJoint { get; private set; }

    private void Awake()
    {
        SpringJoint = GetComponent<SpringJoint>();
        CreateProjectile().Rigidbody.isKinematic = false;
    }

    public Projectile CreateProjectile()
    {
        var projectile = Instantiate(_projectile, _spawnPointProjectile.position, Quaternion.identity);
        projectile.Initialize(_spawnPointProjectile);

        return projectile;
    }
}
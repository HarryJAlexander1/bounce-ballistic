using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts.Level;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    GameObject ProjectilePrefab;
    [SerializeField]
    LevelGenerator LevelGenerator;
    private GameObject _currentProjectile;
    private Player _player;
    // Start is called before the first frame update
    void Start()
    {
        if (LevelGenerator == null)
            LevelGenerator = FindObjectOfType<LevelGenerator>();

        var initialProjectileProperties = new ProjectileProperties( 5, 1, 5, ProjectileProperties.ProjectileType.Lightning);
        //var initialProjectileProperties2 = new ProjectileProperties( 15, 2, 5, ProjectileProperties.ProjectileType.Piercing);
        //var initialProjectileProperties3 = new ProjectileProperties(10, 1, 5, ProjectileProperties.ProjectileType.Explosive);

        _player = new Player(0, new ProjectileProperties[] { initialProjectileProperties /*, initialProjectileProperties2, initialProjectileProperties3 */});
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            FireProjectile();
            Debug.Log("Mouse Clicked at: " + GetMousePosition());
        }
    }

    private void FireProjectile() 
    {
        if ( _currentProjectile != null)
            return;

        var projectile = Instantiate(ProjectilePrefab, transform.position, Quaternion.identity);
        _currentProjectile = projectile;
        var perimeterVertices = LevelGenerator != null ? LevelGenerator.GetPerimeterVertices() : new Vector2[0];
        var projectileProperties = _player.Projectiles[_player.CurrentProjectileIndex];
        var projectileBehaviour = projectile.GetComponent<ProjectileBehaviour>();
        projectileBehaviour.Activate(GetMousePosition(), perimeterVertices, projectileProperties);
        _player.CurrentProjectileIndex = (_player.CurrentProjectileIndex + 1) % _player.Projectiles.Length;
        Debug.Log("Fired Projectile with properties: " + projectileProperties.ProjectileModifier + ", Speed: " + projectileProperties.Speed + ", Damage: " + projectileProperties.Damage + ", Lifetime: " + projectileProperties.Lifetime);
    }

    private Vector2 GetMousePosition() 
    {
        return Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }
}

internal class Player
{
    internal int Score;
    internal ProjectileProperties[] Projectiles;
    internal int CurrentProjectileIndex;

    internal Player(int score, ProjectileProperties[] projectiles)
    {
        Score = score;
        Projectiles = projectiles;
        CurrentProjectileIndex = 0;
    }
}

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
    internal Player PlayerDetails;
    void Awake()
    {
        var initialProjectileProperties = new ProjectileProperties( 5, 1, 5, ProjectileProperties.ProjectileType.Normal);
        //var initialProjectileProperties2 = new ProjectileProperties( 15, 2, 5, ProjectileProperties.ProjectileType.Piercing);
        //var initialProjectileProperties3 = new ProjectileProperties(10, 1, 5, ProjectileProperties.ProjectileType.Explosive);

        PlayerDetails = new Player(0, new ProjectileProperties[] { initialProjectileProperties /*, initialProjectileProperties2, initialProjectileProperties3 */});
    }

    // Start is called before the first frame update
    void Start()
    {
        if (LevelGenerator == null)
            LevelGenerator = FindObjectOfType<LevelGenerator>();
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
        var projectileProperties = PlayerDetails.Projectiles[PlayerDetails.CurrentProjectileIndex];
        var projectileBehaviour = projectile.GetComponent<ProjectileBehaviour>();
        projectileBehaviour.Activate(GetMousePosition(), perimeterVertices, projectileProperties);
        PlayerDetails.CurrentProjectileIndex = (PlayerDetails.CurrentProjectileIndex + 1) % PlayerDetails.Projectiles.Length;
        PlayerDetails.Combo = 0; // Reset combo on projectile fire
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
    internal int Combo;
    internal int MaxCombo;
    internal ProjectileProperties[] Projectiles;
    internal int CurrentProjectileIndex;

    internal Player(int score, ProjectileProperties[] projectiles)
    {
        Score = score;
        Projectiles = projectiles;
        CurrentProjectileIndex = 0;
        Combo = 0;
        MaxCombo = 0;
    }
}

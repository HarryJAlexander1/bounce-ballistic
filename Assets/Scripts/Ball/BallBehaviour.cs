using System;
using Assets.Scripts.Level;
using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    private BallManager _ballManager;

    // Start is called before the first frame update
    void Start()
    {
        var levelGenerator = FindObjectOfType<LevelGenerator>();

        if (levelGenerator != null)
            _ballManager = levelGenerator.GetComponent<BallManager>();
    }

    // Update is called once per frame
    void Update()
    {
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            var projectileBehaviour = collision.gameObject.GetComponent<ProjectileBehaviour>();

            if (projectileBehaviour.ProjectileModifier == ProjectileProperties.ProjectileType.Lightning)
            {
                var ballObj = gameObject;

                _ballManager.HandleLightning(ballObj, projectileBehaviour.Damage);
                return;
            }

            HandleHit(projectileBehaviour);
        }
    }

    private void HandleHit(ProjectileBehaviour projectileBehaviour) 
    {
        var ball = _ballManager.GetBallByObject(gameObject);
        ball?.Downgrade(projectileBehaviour.Damage);
    }
}

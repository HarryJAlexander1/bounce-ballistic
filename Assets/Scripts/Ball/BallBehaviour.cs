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
            HandleHit();
        }
    }

    private void HandleHit() 
    {
        var ball = _ballManager.GetBallByObject(gameObject);

        if (ball != null)
        {
            var ballLevel = ball.Attributes.LevelNo;
            if (ballLevel == 1)
            {
                ball.InitiateDeath();
            }
            else
            {
                ball.Downgrade();
            }
        }
    }
}

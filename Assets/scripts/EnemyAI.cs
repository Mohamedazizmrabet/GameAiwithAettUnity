using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 3f;
    public float pathUpdateInterval = 0.5f;

    private List<Vector3> path;
    private int pathIndex;
    private float pathTimer;

    void Update()
    {
        pathTimer += Time.deltaTime;

        if (pathTimer >= pathUpdateInterval)
        {
            pathTimer = 0;
            path = AStarPathfinding.FindPath(transform.position, player.position);
            pathIndex = 0;
        }

        FollowPath();
    }

    void FollowPath()
    {
        if (path == null || pathIndex >= path.Count) return;

        Vector3 target = path[pathIndex];
        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.1f)
            pathIndex++;
    }
    void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        GameManager.Instance.GameOver();
    }
}
}
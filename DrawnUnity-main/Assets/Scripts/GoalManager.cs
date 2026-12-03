using System.Collections.Generic;
using UnityEngine;

public class GoalManager
{
    public List<Matrix4x4> Matrices { get; } = new List<Matrix4x4>();

    private readonly BoxWorld world;
    private readonly Vector3 size;
    private Vector3 position;

    public GoalManager(BoxWorld world, Vector3 size)
    {
        this.world = world;
        this.size = size;
    }

    public void SpawnGoal(Vector3 at)
    {
        position = at;
        Matrices.Add(Matrix4x4.TRS(position, Quaternion.identity, size));
    }

    public void Tick()
    {
        Vector3 playerPos = CollisionManager.Instance.GetMatrix(world.PlayerId).GetPosition();

        float xDistance = Mathf.Abs(playerPos.x - position.x);
        float yDistance = Mathf.Abs(playerPos.y - position.y);
        float zDistance = Mathf.Abs(playerPos.z - position.z);

        float xLimit = 0.5f + size.x * 0.5f + 0.25f;
        float yLimit = 0.5f + size.y * 0.5f + 0.25f;
        float zLimit = 0.5f + size.z * 0.5f + 0.25f;

        if (xDistance < xLimit && yDistance < yLimit && zDistance < zLimit)
        {
            if (GameUI.Instance != null)
            {
                GameUI.Instance.Win();
            }
        }
    }
}
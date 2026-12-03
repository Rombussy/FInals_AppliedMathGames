using System.Collections.Generic;
using UnityEngine;

public class ObstacleManager
{
    public class Obstacle
    {
        public int Id;
        public int MatrixIndex;
        public Vector3 Position;
        public Vector3 Size;
        public bool Lethal;
    }

    public List<Matrix4x4> Matrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> LethalMatrices { get; } = new List<Matrix4x4>();
    public List<Obstacle> Obstacles { get; } = new List<Obstacle>();

    private readonly BoxWorld world;

    public ObstacleManager(BoxWorld world)
    {
        this.world = world;
    }

    public void SpawnObstacle(Vector3 position, Vector3 size, bool lethal)
    {
        int id = CollisionManager.Instance.RegisterCollider(position, size, false);
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, size);

        Obstacle obstacle = new Obstacle();
        obstacle.Id = id;
        obstacle.Position = position;
        obstacle.Size = size;
        obstacle.Lethal = lethal;

        if (lethal == true)
        {
            obstacle.MatrixIndex = LethalMatrices.Count;
            LethalMatrices.Add(matrix);
        }
        else
        {
            obstacle.MatrixIndex = Matrices.Count;
            Matrices.Add(matrix);
        }

        Obstacles.Add(obstacle);
        CollisionManager.Instance.UpdateMatrix(id, matrix);
    }

    public void Tick()
    {
        Vector3 playerPos = CollisionManager.Instance.GetMatrix(world.PlayerId).GetPosition();

        for (int i = 0; i < Obstacles.Count; i++)
        {
            Obstacle obstacle = Obstacles[i];

            if (obstacle.Lethal == false)
            {
                continue;
            }

            float xDistance = Mathf.Abs(playerPos.x - obstacle.Position.x);
            float yDistance = Mathf.Abs(playerPos.y - obstacle.Position.y);
            float zDistance = Mathf.Abs(playerPos.z - obstacle.Position.z);

            float xLimit = 0.5f + obstacle.Size.x * 0.5f + 0.25f;
            float yLimit = 0.5f + obstacle.Size.y * 0.5f + 0.25f;
            float zLimit = 0.5f + obstacle.Size.z * 0.5f + 0.25f;

            if (xDistance < xLimit && yDistance < yLimit && zDistance < zLimit)
            {
                if (GameUI.Instance != null)
                {
                    if (GameUI.Instance.invincible == false)
                    {
                        GameUI.Instance.Kill();
                    }
                }
            }
        }
    }
}
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager
{
    public class Enemy
    {
        public int Id;
        public int MatrixIndex;
        public Vector3 Position;
        public float Direction;
        public float Speed;
        public float MinX;
        public float MaxX;
        public float DamageCooldown;
        public int Damage;
        public bool Active;
    }

    public List<Matrix4x4> Matrices { get; } = new List<Matrix4x4>();
    public List<Enemy> Enemies { get; } = new List<Enemy>();

    private readonly BoxWorld world;
    private readonly Vector3 enemySize;

    public EnemyManager(BoxWorld world, Vector3 enemySize)
    {
        this.world = world;
        this.enemySize = enemySize;
    }

    public void SpawnEnemy(Vector3 position, float speed, float minX, float maxX)
    {
        int id = CollisionManager.Instance.RegisterCollider(position, enemySize, false);
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, Vector3.one);
        Matrices.Add(matrix);

        Enemy enemy = new Enemy();
        enemy.Id = id;
        enemy.MatrixIndex = Matrices.Count - 1;
        enemy.Position = position;
        enemy.Direction = 1f;
        enemy.Speed = speed;
        enemy.MinX = minX;
        enemy.MaxX = maxX;
        enemy.DamageCooldown = 0f;
        enemy.Damage = 1;
        enemy.Active = true;

        Enemies.Add(enemy);
        CollisionManager.Instance.UpdateMatrix(id, matrix);
    }

    public void Tick(float deltaTime)
    {
        for (int i = 0; i < Enemies.Count; i++)
        {
            Enemy enemy = Enemies[i];

            if (enemy.Active == false)
            {
                continue;
            }

            if (enemy.DamageCooldown > 0f)
            {
                enemy.DamageCooldown = enemy.DamageCooldown - deltaTime;
            }

            enemy.Position.x = enemy.Position.x + enemy.Direction * enemy.Speed * deltaTime;

            if (enemy.Position.x > enemy.MaxX)
            {
                enemy.Position.x = enemy.MaxX;
                enemy.Direction = -1f;
            }

            if (enemy.Position.x < enemy.MinX)
            {
                enemy.Position.x = enemy.MinX;
                enemy.Direction = 1f;
            }

            Matrix4x4 matrix = Matrix4x4.TRS(enemy.Position, Quaternion.identity, Vector3.one);
            Matrices[enemy.MatrixIndex] = matrix;
            CollisionManager.Instance.UpdateCollider(enemy.Id, enemy.Position, enemySize);
            CollisionManager.Instance.UpdateMatrix(enemy.Id, matrix);

            List<int> collidingIds = new List<int>();
            CollisionManager.Instance.CheckCollision(enemy.Id, enemy.Position, out collidingIds);

            if (collidingIds.Contains(world.PlayerId) == true)
            {
                if (GameUI.Instance != null)
                {
                    if (GameUI.Instance.invincible == true)
                    {
                        DespawnEnemy(enemy);
                    }
                    else
                    {
                        if (enemy.DamageCooldown <= 0f)
                        {
                            GameUI.Instance.TakeDamage(enemy.Damage);
                            DespawnEnemy(enemy);
                        }
                    }
                }
            }
        }
    }

    public void DespawnEnemy(Enemy enemy)
    {
        enemy.Active = false;

        Matrix4x4 hidden = Matrix4x4.TRS(enemy.Position, Quaternion.identity, Vector3.zero);
        Matrices[enemy.MatrixIndex] = hidden;

        CollisionManager.Instance.UpdateCollider(enemy.Id, enemy.Position, Vector3.zero);
        CollisionManager.Instance.UpdateMatrix(enemy.Id, hidden);
    }
}
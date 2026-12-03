using System.Collections.Generic;
using UnityEngine;

public class FireballManager
{
    public class Fireball
    {
        public Vector3 Position;
        public float Life;
        public bool Active;
    }

    public List<Matrix4x4> Matrices { get; } = new List<Matrix4x4>();
    public List<Fireball> Fireballs { get; } = new List<Fireball>();

    private readonly EnemyManager enemies;
    private readonly float speed;
    private readonly float lifetime;
    private readonly Vector3 size;

    public FireballManager(EnemyManager enemies, float speed, float lifetime, Vector3 size)
    {
        this.enemies = enemies;
        this.speed = speed;
        this.lifetime = lifetime;
        this.size = size;
    }

    public void Fire(Vector3 start)
    {
        Fireball ball = new Fireball();
        ball.Position = start;
        ball.Life = lifetime;
        ball.Active = true;

        Fireballs.Add(ball);
        Matrices.Add(Matrix4x4.TRS(ball.Position, Quaternion.identity, size));
    }

    public void Tick(float deltaTime)
    {
        for (int i = 0; i < Fireballs.Count; i++)
        {
            Fireball ball = Fireballs[i];

            if (ball.Active == false)
            {
                continue;
            }

            ball.Position.x = ball.Position.x + speed * deltaTime;
            ball.Life = ball.Life - deltaTime;

            Matrices[i] = Matrix4x4.TRS(ball.Position, Quaternion.identity, size);

            bool hitSomething = CheckHits(ball);

            if (ball.Life <= 0f || hitSomething == true)
            {
                ball.Active = false;
                Matrices[i] = Matrix4x4.TRS(ball.Position, Quaternion.identity, Vector3.zero);
            }
        }
    }

    private bool CheckHits(Fireball ball)
    {
        float limit = size.x * 0.5f + 0.5f + 0.1f;

        for (int i = 0; i < enemies.Enemies.Count; i++)
        {
            EnemyManager.Enemy enemy = enemies.Enemies[i];

            if (enemy.Active == false)
            {
                continue;
            }

            float xDistance = Mathf.Abs(ball.Position.x - enemy.Position.x);
            float yDistance = Mathf.Abs(ball.Position.y - enemy.Position.y);
            float zDistance = Mathf.Abs(ball.Position.z - enemy.Position.z);

            if (xDistance < limit && yDistance < limit && zDistance < limit)
            {
                enemies.DespawnEnemy(enemy);
                return true;
            }
        }

        return false;
    }
}
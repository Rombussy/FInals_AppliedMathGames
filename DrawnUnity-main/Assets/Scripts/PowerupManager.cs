using System.Collections.Generic;
using UnityEngine;

public class PowerupManager
{
    public class Pickup
    {
        public int MatrixIndex;
        public Vector3 Position;
        public Vector3 Size;
        public float Angle;
        public float Duration;
        public int Type;
        public bool Active;
    }

    public List<Matrix4x4> Matrices { get; } = new List<Matrix4x4>();
    public List<Matrix4x4> InvincibleMatrices { get; } = new List<Matrix4x4>();
    public List<Pickup> Pickups { get; } = new List<Pickup>();

    private readonly BoxWorld world;
    private readonly float spinSpeed;

    public PowerupManager(BoxWorld world, float spinSpeed)
    {
        this.world = world;
        this.spinSpeed = spinSpeed;
    }

    public void SpawnLife(Vector3 position, Vector3 size)
    {
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, size);

        Pickup pickup = new Pickup();
        pickup.MatrixIndex = Matrices.Count;
        pickup.Position = position;
        pickup.Size = size;
        pickup.Angle = 0f;
        pickup.Duration = 0f;
        pickup.Type = 0;
        pickup.Active = true;

        Matrices.Add(matrix);
        Pickups.Add(pickup);
    }

    public void SpawnInvincible(Vector3 position, Vector3 size, float duration)
    {
        Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, size);

        Pickup pickup = new Pickup();
        pickup.MatrixIndex = InvincibleMatrices.Count;
        pickup.Position = position;
        pickup.Size = size;
        pickup.Angle = 0f;
        pickup.Duration = duration;
        pickup.Type = 1;
        pickup.Active = true;

        InvincibleMatrices.Add(matrix);
        Pickups.Add(pickup);
    }

    public void Tick(float deltaTime)
    {
        Vector3 playerPos = CollisionManager.Instance.GetMatrix(world.PlayerId).GetPosition();

        for (int i = 0; i < Pickups.Count; i++)
        {
            Pickup pickup = Pickups[i];

            if (pickup.Active == false)
            {
                continue;
            }

            List<Matrix4x4> target = Matrices;

            if (pickup.Type == 1)
            {
                target = InvincibleMatrices;
            }

            pickup.Angle = pickup.Angle + spinSpeed * deltaTime;

            Quaternion rotation = Quaternion.Euler(0f, pickup.Angle, 0f);
            Vector3 halfSize = pickup.Size * 0.5f;
            Vector3 spinPosition = pickup.Position + halfSize - (rotation * halfSize);

            target[pickup.MatrixIndex] = Matrix4x4.TRS(spinPosition, rotation, pickup.Size);

            float xDistance = Mathf.Abs(playerPos.x - pickup.Position.x);
            float yDistance = Mathf.Abs(playerPos.y - pickup.Position.y);
            float zDistance = Mathf.Abs(playerPos.z - pickup.Position.z);

            float xLimit = 0.5f + pickup.Size.x * 0.5f + 0.25f;
            float yLimit = 0.5f + pickup.Size.y * 0.5f + 0.25f;
            float zLimit = 0.5f + pickup.Size.z * 0.5f + 0.25f;

            if (xDistance < xLimit && yDistance < yLimit && zDistance < zLimit)
            {
                if (GameUI.Instance != null)
                {
                    if (pickup.Type == 0)
                    {
                        GameUI.Instance.AddLife();
                    }
                    else
                    {
                        GameUI.Instance.MakeInvincible(pickup.Duration);
                    }
                }

                pickup.Active = false;

                Matrix4x4 hidden = Matrix4x4.TRS(pickup.Position, Quaternion.identity, Vector3.zero);
                target[pickup.MatrixIndex] = hidden;
            }
        }
    }
}
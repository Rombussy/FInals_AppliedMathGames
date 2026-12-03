using UnityEngine;
using System.Collections.Generic;

public class PlayerController
{
    private readonly BoxWorld world;
    private readonly PlayerCameraFollow cameraFollow;
    private readonly float speed;
    private readonly float gravity;

    private readonly float jumpV;
    private readonly float jumpGravity;
    private readonly float groundDistance;

    private Vector3 position;
    private Vector3 velocity;
    private bool isGrounded;

    public PlayerController(BoxWorld world, PlayerCameraFollow cameraFollow, Vector3 startPosition, float speed, float gravity, float jumpVelocity, float jumpGravity, float groundDistance)
    {
        this.world = world;
        this.cameraFollow = cameraFollow;
        this.speed = speed;
        this.gravity = gravity;
        this.jumpV = jumpVelocity;
        this.jumpGravity = jumpGravity;
        this.groundDistance = groundDistance;
        position = startPosition;
    }

    public void Tick(float deltaTime)
    {
        isGrounded = GroundCheck();

        if (isGrounded == true)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                velocity.y = jumpV;
                isGrounded = false;
            }
        }

        ApplyGravity(deltaTime);
        MoveHorizontal(deltaTime);
        MoveVertical(deltaTime);

        world.MovePlayer(position);

        if (cameraFollow != null)
        {
            cameraFollow.SetPlayerPosition(position);
        }
    }

    private bool GroundCheck()
    {
        if (velocity.y > 0f)
        {
            return false;
        }

        Vector3 checkG = position + Vector3.down * groundDistance;

        List<int> collidingIds = new List<int>();
        bool hitSomething = CollisionManager.Instance.CheckCollision(world.PlayerId, checkG, out collidingIds);

        return hitSomething;
    }

    private void ApplyGravity(float deltaTime)
    {
        float g;

        if (velocity.y > 0f)
        {
            g = jumpGravity;
        }
        else
        {
            g = gravity;
        }

        velocity.y = velocity.y - g * deltaTime;
    }

    private void MoveHorizontal(float deltaTime)
    {
        float input = 0;

        if (Input.GetKey(KeyCode.A))
        {
            input = input - 1;
        }
        if (Input.GetKey(KeyCode.D))
        {
            input = input + 1;
        }

        float currentSpeed;

        if (isGrounded == true)
        {
            currentSpeed = speed;
        }
        else
        {
            currentSpeed = speed * 0.5f;
        }

        Vector3 target = position;
        target.x = target.x + input * currentSpeed * deltaTime;

        if (IsBlocked(target) == false)
        {
            position.x = target.x;
        }
    }

    private void MoveVertical(float deltaTime)
    {
        Vector3 target = position;
        target.y = target.y + velocity.y * deltaTime;

        if (IsBlocked(target) == true)
        {
            velocity.y = 0f;
        }
        else
        {
            position.y = target.y;
        }
    }

    private bool IsBlocked(Vector3 proposedPosition)
    {
        List<int> collidingIds = new List<int>();
        bool blocked = CollisionManager.Instance.CheckCollision(world.PlayerId, proposedPosition, out collidingIds);

        return blocked;
    }
}
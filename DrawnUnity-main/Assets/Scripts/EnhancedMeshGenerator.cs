using System.Collections.Generic;
using UnityEngine;

public class EnhancedMeshGenerator : MonoBehaviour
{
    [Header("Rendering")]
    public Material material;
    public int instanceCount = 100;
    public float width = 1f;
    public float height = 1f;
    public float depth = 1f;

    [Header("Culling")]
    public float cullDistance = 40f;
    public float cullSide = 12f;

    [Header("Player")]
    public float movementSpeed = 5f;
    public float gravity = 9.8f;
    public float jumpVelocity = 10f;
    public float jumpGravity = 20f;
    public float groundDistance = 0.2f;

    [Header("Enemies")]
    public Material enemyMaterial;
    public float enemySpeed = 3f;
    public Vector3 enemyA = new Vector3(-10f, 1f, 0f);
    public Vector3 enemyB = new Vector3(10f, 1f, 0f);
    public Vector2 enemyPatrolX = new Vector2(-20f, 20f);

    [Header("Obstacles")]
    public Material obstacleMaterial;
    public Vector3 obstacleSize = new Vector3(2f, 2f, 1f);
    public Vector3 lethalSize = new Vector3(3f, 3f, 1f);
    public Vector3 obstacleA = new Vector3(-5f, 1f, 0f);
    public Vector3 obstacleB = new Vector3(5f, 1f, 0f);
    public Vector3 lethalA = new Vector3(14f, 1f, 0f);
    public Vector3 lethalB = new Vector3(20f, 1f, 0f);

    [Header("Powerups")]
    public Material powerupMaterial;
    public Material invincibleMaterial;
    public Vector3 lifePickupA = new Vector3(3f, 1f, 0f);
    public Vector3 invinciblePickupA = new Vector3(6f, 1f, 0f);
    public Vector3 powerupSize = new Vector3(1f, 1f, 1f);
    public float powerupSpinSpeed = 90f;
    public float invincibleDuration = 5f;

    [Header("Fireball")]
    public Material fireballMaterial;
    public float fireballSpeed = 12f;
    public float fireballLifetime = 3f;
    public Vector3 fireballSize = new Vector3(1f, 1f, 1f);

    [Header("Goal")]
    public Material goalMaterial;
    public Vector3 goalA = new Vector3(8f, 1f, 0f);
    public Vector3 goalSize = new Vector3(1.5f, 2f, 1f);

    [Header("Camera")]
    public PlayerCameraFollow cameraFollow;

    [Header("World Layout")]
    public float constantZPosition = 0f;
    public float minX = -50f;
    public float maxX = 50f;
    public float minY = -50f;
    public float maxY = 50f;

    [Header("Ground")]
    public float groundY = -20f;
    public float groundWidth = 200f;
    public float groundDepth = 1f;

    private BoxWorld world;
    private PlayerController player;
    private InstancedBoxRenderer boxRenderer;
    private EnemyManager enemyManager;
    private InstancedBoxRenderer enemyRenderer;
    private ObstacleManager obstacleManager;
    private InstancedBoxRenderer obstacleRenderer;
    private InstancedBoxRenderer lethalRenderer;
    private PowerupManager powerupManager;
    private InstancedBoxRenderer powerupRenderer;
    private InstancedBoxRenderer invincibleRenderer;
    private FireballManager fireballManager;
    private InstancedBoxRenderer fireballRenderer;
    private GoalManager goalManager;
    private InstancedBoxRenderer goalRenderer;
    private CameraRangeCuller culler;

    void Start()
    {
        SetupCamera();
        CollisionManager.Instance.Reset();

        Mesh mesh = CubeMeshBuilder.Build(width, height, depth);
        Mesh pyramidMesh = PyramidMesh.Build();
        Mesh sphereMesh = SphereMesh.Build();

        boxRenderer = new InstancedBoxRenderer(mesh, material);

        if (enemyMaterial != null)
        {
            enemyMaterial.enableInstancing = true;
            enemyRenderer = new InstancedBoxRenderer(mesh, enemyMaterial);
        }

        if (obstacleMaterial != null)
        {
            obstacleMaterial.enableInstancing = true;
            obstacleRenderer = new InstancedBoxRenderer(mesh, obstacleMaterial);
            lethalRenderer = new InstancedBoxRenderer(pyramidMesh, obstacleMaterial);
        }

        if (powerupMaterial != null)
        {
            powerupMaterial.enableInstancing = true;
            powerupRenderer = new InstancedBoxRenderer(mesh, powerupMaterial);
        }

        if (invincibleMaterial != null)
        {
            invincibleMaterial.enableInstancing = true;
            invincibleRenderer = new InstancedBoxRenderer(mesh, invincibleMaterial);
        }

        if (fireballMaterial != null)
        {
            fireballMaterial.enableInstancing = true;
            fireballRenderer = new InstancedBoxRenderer(sphereMesh, fireballMaterial);
        }

        if (goalMaterial != null)
        {
            goalMaterial.enableInstancing = true;
            goalRenderer = new InstancedBoxRenderer(mesh, goalMaterial);
        }

        if (cameraFollow != null)
        {
            Camera cam = cameraFollow.GetComponent<Camera>();
            if (cam != null)
            {
                culler = new CameraRangeCuller(cam, cullDistance, cullSide);
            }
        }

        world = new BoxWorld(width, height, depth);

        Vector3 playerStart = new Vector3(0, 10, constantZPosition);
        world.CreatePlayer(playerStart);
        world.CreateGround(new Vector3(0, groundY, constantZPosition), groundWidth, groundDepth);
        world.SpawnRandomBoxes(instanceCount - 2, new Vector2(minX, maxX), new Vector2(minY, maxY), constantZPosition);

        enemyManager = new EnemyManager(world, new Vector3(width, height, depth));
        enemyManager.SpawnEnemy(enemyA, enemySpeed, enemyPatrolX.x, enemyPatrolX.y);
        enemyManager.SpawnEnemy(enemyB, enemySpeed, enemyPatrolX.x, enemyPatrolX.y);

        obstacleManager = new ObstacleManager(world);
        obstacleManager.SpawnObstacle(obstacleA, obstacleSize, false);
        obstacleManager.SpawnObstacle(obstacleB, obstacleSize, false);
        obstacleManager.SpawnObstacle(lethalA, lethalSize, true);
        obstacleManager.SpawnObstacle(lethalB, lethalSize, true);

        powerupManager = new PowerupManager(world, powerupSpinSpeed);
        powerupManager.SpawnLife(lifePickupA, powerupSize);
        powerupManager.SpawnInvincible(invinciblePickupA, powerupSize, invincibleDuration);

        fireballManager = new FireballManager(enemyManager, fireballSpeed, fireballLifetime, fireballSize);

        goalManager = new GoalManager(world, goalSize);
        goalManager.SpawnGoal(goalA);

        player = new PlayerController(world, cameraFollow, playerStart, movementSpeed, gravity, jumpVelocity, jumpGravity, groundDistance);
    }

    void Update()
    {
        player.Tick(Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.F))
        {
            Vector3 playerPos = CollisionManager.Instance.GetMatrix(world.PlayerId).GetPosition();
            fireballManager.Fire(playerPos);
        }

        enemyManager.Tick(Time.deltaTime);
        obstacleManager.Tick();
        powerupManager.Tick(Time.deltaTime);
        fireballManager.Tick(Time.deltaTime);
        goalManager.Tick();

        boxRenderer.Render(world.Matrices);

        RenderCulled(enemyRenderer, enemyManager.Matrices);
        RenderCulled(obstacleRenderer, obstacleManager.Matrices);
        RenderCulled(lethalRenderer, obstacleManager.LethalMatrices);
        RenderCulled(powerupRenderer, powerupManager.Matrices);
        RenderCulled(invincibleRenderer, powerupManager.InvincibleMatrices);
        RenderCulled(fireballRenderer, fireballManager.Matrices);
        RenderCulled(goalRenderer, goalManager.Matrices);
    }

    private void RenderCulled(InstancedBoxRenderer renderer, List<Matrix4x4> matrices)
    {
        if (renderer == null)
        {
            return;
        }

        if (culler != null)
        {
            renderer.Render(culler.Cull(matrices));
        }
        else
        {
            renderer.Render(matrices);
        }
    }

    private void SetupCamera()
    {
        if (cameraFollow != null)
        {
            return;
        }

        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            cameraFollow = mainCamera.GetComponent<PlayerCameraFollow>();
            if (cameraFollow == null)
            {
                cameraFollow = mainCamera.gameObject.AddComponent<PlayerCameraFollow>();
            }
        }
        else
        {
            GameObject cameraObj = new GameObject("PlayerCamera");
            Camera cam = cameraObj.AddComponent<Camera>();
            cameraFollow = cameraObj.AddComponent<PlayerCameraFollow>();
            cam.tag = "MainCamera";
        }

        cameraFollow.offset = new Vector3(0, 0, -15);
        cameraFollow.smoothSpeed = 0.1f;
    }

    public void AddRandomBox()
    {
        world.AddRandomBox(new Vector2(minX, maxX), new Vector2(minY, maxY), constantZPosition);
    }
}
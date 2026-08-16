using System.Collections.Generic;
using UnityEngine;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance;

    public int currentRound = 1;
    public int consecutiveLosses = 0;

    public List<RunRecorder.Snapshot> lastRun;
    public List<float> lastShotTimes;

    public bool shouldSpawnGhost = false;

    [Header("Player Prefabs")]
    [SerializeField] private GameObject[] playerPrefabs;

    [Header("Gun Prefabs")]
    [SerializeField] private GameObject[] gunPrefabs;

    [Header("Ghost")]
    [SerializeField] private GameObject ghostPrefab;

    [Header("Enemies")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject enemyShooterPrefab;
    [SerializeField] private GameObject enemyTankPrefab;
    [SerializeField] private GameObject enemyBossPrefab;

    [Header("Boss Settings")]
    [SerializeField] private int bossEveryXRounds = 5;

    [Header("Enemy Difficulty")]
    [SerializeField] private float earlyNormalChance = 90f;
    [SerializeField] private float lateNormalChance = 30f;

    [SerializeField] private float earlyShooterChance = 10f;
    [SerializeField] private float lateShooterChance = 35f;

    [SerializeField] private float earlyTankChance = 0f;
    [SerializeField] private float lateTankChance = 35f;

    [Header("Spawns")]
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private Transform enemySpawnPoint;

    private bool isStartingRound = false;

    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        Instance = this;

        if (playerSpawnPoint == null)
        {
            GameObject spawn =
                GameObject.Find("PlayerSpawn");

            if (spawn != null)
                playerSpawnPoint = spawn.transform;
        }

        if (enemySpawnPoint == null)
        {
            GameObject spawn =
                GameObject.Find("EnemySpawn");

            if (spawn != null)
                enemySpawnPoint = spawn.transform;
        }

        Debug.Log(
            "RunManager: START | " +
            "Boss Prefab = " +
            (
                enemyBossPrefab != null
                    ? enemyBossPrefab.name
                    : "NULL"
            )
        );
    }

    private void Start()
    {
    }

    // =====================================================
    // START GAME
    // =====================================================

    public void StartGame()
    {
        if (isStartingRound)
            return;

        isStartingRound = true;

        currentRound = 1;
        consecutiveLosses = 0;

        lastRun = null;
        lastShotTimes = null;
        shouldSpawnGhost = false;

        RemoveOldGhosts();
        RemoveOldPlayers();
        RemoveOldEnemies();

        SpawnPlayer();
        SpawnEnemy();

        isStartingRound = false;

        Debug.Log(
            "GAME STARTED | ROUND = " +
            currentRound
        );
    }

    // =====================================================
    // SAVE RUN
    // =====================================================

    public void SaveRun(
        List<RunRecorder.Snapshot> snapshots,
        List<float> shotTimes)
    {
        Debug.Log(
            "RunManager: SaveRun() called"
        );

        if (snapshots == null ||
            snapshots.Count == 0)
        {
            Debug.LogWarning(
                "RunManager: Немає Snapshots для збереження!"
            );

            return;
        }

        lastRun =
            new List<RunRecorder.Snapshot>(
                snapshots
            );

        if (shotTimes != null)
        {
            lastShotTimes =
                new List<float>(
                    shotTimes
                );
        }
        else
        {
            lastShotTimes =
                new List<float>();
        }

        shouldSpawnGhost = true;

        Debug.Log(
            "RunManager: RUN SAVED | " +
            "SNAPSHOTS = " +
            lastRun.Count +
            " | SHOTS = " +
            lastShotTimes.Count +
            " | shouldSpawnGhost = " +
            shouldSpawnGhost
        );
    }

    // =====================================================
    // SAVE CURRENT RUN
    // =====================================================

    public void SaveCurrentRun()
    {
        Debug.Log(
            "RunManager: SaveCurrentRun()"
        );

        GameObject player =
            GameObject.FindGameObjectWithTag(
                "Player1"
            );

        if (player == null)
        {
            Debug.LogError(
                "RunManager: Player1 не знайдений!"
            );

            return;
        }

        Debug.Log(
            "RunManager: Player found = " +
            player.name
        );

        RunRecorder recorder =
            player.GetComponent<RunRecorder>();

        if (recorder == null)
        {
            Debug.LogError(
                "RunManager: RunRecorder не знайдений!"
            );

            return;
        }

        Debug.Log(
            "RunManager: Recorder found | " +
            "Snapshots = " +
            recorder.snapshots.Count +
            " | Shots = " +
            recorder.shotTimes.Count
        );

        SaveRun(
            recorder.snapshots,
            recorder.shotTimes
        );
    }

    // =====================================================
    // GHOST DATA
    // =====================================================

    public void ClearGhostData()
    {
        lastRun = null;
        lastShotTimes = null;
        shouldSpawnGhost = false;

        Debug.Log(
            "RunManager: Ghost data CLEARED"
        );
    }

    // =====================================================
    // RETRY SAME ROUND
    // =====================================================

    public void RetryCurrentRound()
    {
        if (isStartingRound)
            return;

        isStartingRound = true;

        Debug.Log(
            "RETRY ROUND = " +
            currentRound
        );

        RemoveOldGhosts();
        RemoveOldPlayers();
        RemoveOldEnemies();

        SpawnGhost();
        SpawnPlayer();
        SpawnEnemy();

        isStartingRound = false;
    }

    // =====================================================
    // NEXT ROUND
    // =====================================================

    public void StartNextRound()
    {
        if (isStartingRound)
        {
            Debug.LogWarning(
                "RunManager: StartNextRound already running!"
            );

            return;
        }

        isStartingRound = true;

        currentRound++;

        consecutiveLosses = 0;

        RemoveOldGhosts();
        RemoveOldPlayers();
        RemoveOldEnemies();

        ClearGhostData();

        SpawnPlayer();
        SpawnEnemy();

        isStartingRound = false;

        Debug.Log(
            "STARTED NEXT ROUND = " +
            currentRound
        );
    }

    // =====================================================
    // REMOVE PLAYERS
    // =====================================================

    private void RemoveOldPlayers()
    {
        GameObject[] players =
            GameObject.FindGameObjectsWithTag(
                "Player1"
            );

        foreach (GameObject player in players)
        {
            if (player != null)
            {
                DestroyImmediate(player);
            }
        }
    }

    // =====================================================
    // REMOVE GHOSTS
    // =====================================================

    private void RemoveOldGhosts()
    {
        GameObject[] ghosts =
            GameObject.FindGameObjectsWithTag(
                "Ghost"
            );

        int removedCount = 0;

        foreach (GameObject ghost in ghosts)
        {
            if (ghost == null)
                continue;

            Debug.Log(
                "REMOVING OLD GHOST = " +
                ghost.name
            );

            DestroyImmediate(ghost);

            removedCount++;
        }

        if (removedCount > 0)
        {
            Debug.Log(
                "OLD GHOSTS REMOVED = " +
                removedCount
            );
        }
    }

    // =====================================================
    // REMOVE ENEMIES
    // =====================================================

    private void RemoveOldEnemies()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag(
                "Enemy"
            );

        foreach (GameObject enemy in enemies)
        {
            if (enemy == null)
                continue;

            Debug.Log(
                "REMOVING OLD ENEMY = " +
                enemy.name
            );

            DestroyImmediate(enemy);
        }
    }

    // =====================================================
    // SPAWN PLAYER
    // =====================================================

    public void SpawnPlayer()
    {
        if (playerPrefabs == null ||
            playerPrefabs.Length == 0)
        {
            Debug.LogError(
                "RunManager: Character Prefabs не призначені!"
            );

            return;
        }

        if (playerSpawnPoint == null)
        {
            Debug.LogError(
                "RunManager: PlayerSpawn не знайдений!"
            );

            return;
        }

        int selectedCharacter =
            PlayerPrefs.GetInt(
                "SelectedCharacter",
                0
            );

        if (
            selectedCharacter < 0 ||
            selectedCharacter >=
            playerPrefabs.Length
        )
        {
            selectedCharacter = 0;
        }

        GameObject selectedPrefab =
            playerPrefabs[selectedCharacter];

        if (selectedPrefab == null)
        {
            Debug.LogError(
                "RunManager: Player Prefab для персонажа " +
                selectedCharacter +
                " не призначений!"
            );

            return;
        }

        Debug.Log(
            "SPAWNING CHARACTER " +
            selectedCharacter +
            " = " +
            selectedPrefab.name
        );

        GameObject newPlayer =
            Instantiate(
                selectedPrefab,
                playerSpawnPoint.position,
                playerSpawnPoint.rotation
            );

        newPlayer.name = "Player1";
        newPlayer.tag = "Player1";

        SpawnSelectedGun(newPlayer);

        Debug.Log(
            "SPAWNED PLAYER = " +
            newPlayer.name +
            " | PREFAB = " +
            selectedPrefab.name
        );
    }

    // =====================================================
    // SPAWN SELECTED GUN
    // =====================================================

    private void SpawnSelectedGun(
        GameObject character)
    {
        if (gunPrefabs == null ||
            gunPrefabs.Length == 0)
        {
            Debug.LogError(
                "RunManager: Gun Prefabs not assigned!"
            );

            return;
        }

        int selectedGun =
            PlayerPrefs.GetInt(
                "SelectedGun",
                0
            );

        if (
            selectedGun < 0 ||
            selectedGun >= gunPrefabs.Length
        )
        {
            selectedGun = 0;
        }

        GameObject gunPrefab =
            gunPrefabs[selectedGun];

        if (gunPrefab == null)
        {
            Debug.LogError(
                "RunManager: Selected Gun Prefab is null!"
            );

            return;
        }

        Transform gunMount =
            FindGunMount(character);

        if (gunMount == null)
        {
            Debug.LogError(
                "RunManager: Не знайдено WeaponPoint/Gun у " +
                character.name
            );

            return;
        }

        GameObject gun =
            Instantiate(
                gunPrefab,
                gunMount
            );

        gun.name =
            gunPrefab.name;

        gun.transform.localPosition =
            Vector3.zero;

        gun.transform.localRotation =
            Quaternion.identity;

        gun.transform.localScale =
            Vector3.one;

        Debug.Log(
            "SPAWNED GUN = " +
            gun.name +
            " | MOUNT = " +
            gunMount.name +
            " | CHARACTER = " +
            character.name
        );
    }

    // =====================================================
    // FIND GUN MOUNT
    // =====================================================

    private Transform FindGunMount(
        GameObject character)
    {
        Transform weaponPoint =
            character.transform.Find(
                "WeaponPoint"
            );

        if (weaponPoint != null)
        {
            Transform gun =
                weaponPoint.Find(
                    "Gun"
                );

            if (gun != null)
                return gun;

            return weaponPoint;
        }

        Transform[] allChildren =
            character.GetComponentsInChildren<Transform>(
                true
            );

        foreach (
            Transform child
            in allChildren
        )
        {
            if (child.name == "Gun")
                return child;
        }

        foreach (
            Transform child
            in allChildren
        )
        {
            if (child.name == "WeaponPoint")
                return child;
        }

        return null;
    }

    // =====================================================
    // SPAWN ENEMY
    // =====================================================

    public void SpawnEnemy()
    {
        if (enemySpawnPoint == null)
        {
            Debug.LogError(
                "RunManager: EnemySpawn не знайдений!"
            );

            return;
        }

        GameObject prefabToSpawn = null;

        // =================================================
        // BOSS EVERY X ROUNDS
        // =================================================

        if (
            bossEveryXRounds > 0 &&
            currentRound %
            bossEveryXRounds == 0
        )
        {
            prefabToSpawn =
                enemyBossPrefab;

            Debug.Log(
                "================================"
            );

            Debug.Log(
                "ROUND " +
                currentRound +
                " → BOSS ROUND!"
            );

            Debug.Log(
                "BOSS SPAWN CHANCE = 100%"
            );

            Debug.Log(
                "================================"
            );
        }
        else
        {
            // =============================================
            // NORMAL / SHOOTER / TANK
            // =============================================

            prefabToSpawn =
                GetRandomEnemyPrefab();

            if (prefabToSpawn == null)
            {
                Debug.LogError(
                    "RunManager: Не вдалося вибрати Enemy!"
                );

                return;
            }
        }

        // =================================================
        // SPAWN
        // =================================================

        GameObject enemy =
            Instantiate(
                prefabToSpawn,
                enemySpawnPoint.position,
                enemySpawnPoint.rotation
            );

        enemy.tag = "Enemy";

        Debug.Log(
            "SPAWNED ENEMY = " +
            enemy.name +
            " | ROUND = " +
            currentRound +
            " | TAG = " +
            enemy.tag
        );
    }

    // =====================================================
    // RANDOM ENEMY SELECTION
    // =====================================================

    private GameObject GetRandomEnemyPrefab()
    {
        if (enemyPrefab == null &&
            enemyShooterPrefab == null &&
            enemyTankPrefab == null)
        {
            return null;
        }

        float progression =
            Mathf.Clamp01(
                (currentRound - 1) / 20f
            );

        float normalChance =
            Mathf.Lerp(
                earlyNormalChance,
                lateNormalChance,
                progression
            );

        float shooterChance =
            Mathf.Lerp(
                earlyShooterChance,
                lateShooterChance,
                progression
            );

        float tankChance =
            Mathf.Lerp(
                earlyTankChance,
                lateTankChance,
                progression
            );

        if (enemyPrefab == null)
            normalChance = 0f;

        if (enemyShooterPrefab == null)
            shooterChance = 0f;

        if (enemyTankPrefab == null)
            tankChance = 0f;

        float totalChance =
            normalChance +
            shooterChance +
            tankChance;

        if (totalChance <= 0f)
            return null;

        float randomValue =
            Random.Range(
                0f,
                totalChance
            );

        if (randomValue < normalChance)
        {
            Debug.Log(
                "ENEMY ROULETTE | ROUND = " +
                currentRound +
                " | NORMAL | CHANCE = " +
                normalChance.ToString("0.0") +
                "%"
            );

            return enemyPrefab;
        }

        randomValue -= normalChance;

        if (randomValue < shooterChance)
        {
            Debug.Log(
                "ENEMY ROULETTE | ROUND = " +
                currentRound +
                " | SHOOTER | CHANCE = " +
                shooterChance.ToString("0.0") +
                "%"
            );

            return enemyShooterPrefab;
        }

        Debug.Log(
            "ENEMY ROULETTE | ROUND = " +
            currentRound +
            " | TANK | CHANCE = " +
            tankChance.ToString("0.0") +
            "%"
        );

        return enemyTankPrefab;
    }

    // =====================================================
    // SPAWN GHOST
    // =====================================================

    public void SpawnGhost()
    {
        if (!shouldSpawnGhost)
            return;

        if (ghostPrefab == null)
        {
            Debug.LogError(
                "RunManager: Ghost Prefab не призначений!"
            );

            return;
        }

        if (playerSpawnPoint == null)
            return;

        if (
            lastRun == null ||
            lastRun.Count == 0
        )
        {
            Debug.LogWarning(
                "RunManager: Немає lastRun для Ghost!"
            );

            return;
        }

        // =================================================
        // IMPORTANT:
        // ALWAYS REMOVE OLD GHOSTS BEFORE SPAWNING ONE
        // =================================================

        RemoveOldGhosts();

        GameObject ghost =
            Instantiate(
                ghostPrefab,
                playerSpawnPoint.position,
                playerSpawnPoint.rotation
            );

        ghost.name = "Ghost";

        if (!ghost.CompareTag("Ghost"))
        {
            ghost.tag = "Ghost";
        }

        SpawnSelectedGun(ghost);

        Debug.Log(
            "GHOST SPAWNED WITH SELECTED GUN"
        );

        GhostReplay replay =
            ghost.GetComponent<GhostReplay>();

        if (replay != null)
        {
            replay.StartReplay(
                lastRun,
                lastShotTimes
            );
        }
        else
        {
            Debug.LogError(
                "RunManager: На Ghost немає GhostReplay!"
            );
        }
    }
}


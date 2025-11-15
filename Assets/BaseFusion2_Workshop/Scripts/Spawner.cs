using Fusion;
using Fusion.Sockets;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Spawner : MonoBehaviour, INetworkRunnerCallbacks
{
    [HideInInspector] public NetworkRunner _runner;

    [Header("Player Settings")]
    [SerializeField] private NetworkPrefabRef _playerPrefab;
    [SerializeField] private List<Transform> spawnPositions = new List<Transform>();

    private Dictionary<PlayerRef, NetworkObject> _spawnedCharacters =
        new Dictionary<PlayerRef, NetworkObject>();

    [Header("Collectible Settings")]
    [SerializeField] private NetworkPrefabRef collectiblePrefab;
    [SerializeField] private List<Transform> collectibleSpawnPositions = new List<Transform>();

    [SerializeField] private int totalCollectiblesToSpawn = 3;   // 👈 los necesarios para ganar
    [SerializeField] private float collectibleSpawnInterval = 1f;

    private int _collectiblesSpawned = 0;
    private bool _isSpawningCollectibles = false;

    // ---------------- Iniciar partida ----------------
    public async void StartGame(GameMode mode)
    {
        if (_runner != null)
            return;

        _runner = gameObject.AddComponent<NetworkRunner>();
        _runner.ProvideInput = true;
        _runner.AddCallbacks(this);

        var scene = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex);

        await _runner.StartGame(new StartGameArgs
        {
            GameMode     = mode,
            SessionName  = "TallerFusion2",
            Scene        = scene,
            SceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>()
        });
    }

    // ---------------- Players ----------------

    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        if (!runner.IsServer)
            return;

        int spawnIndex = _spawnedCharacters.Count;
        if (spawnIndex >= spawnPositions.Count && spawnPositions.Count > 0)
            spawnIndex = spawnIndex % spawnPositions.Count;

        Vector3 spawnPos = spawnPositions.Count > 0
            ? spawnPositions[spawnIndex].position
            : Vector3.zero;

        NetworkObject networkPlayerObject =
            runner.Spawn(_playerPrefab, spawnPos, Quaternion.identity, player);

        _spawnedCharacters.Add(player, networkPlayerObject);

        // Asignar número de jugador
        Player p = networkPlayerObject.GetComponent<Player>();
        if (p != null)
        {
            p.InitPlayerNumber(spawnIndex + 1);
        }

        // Empezar a generar collectibles solo UNA vez
        if (!_isSpawningCollectibles)
        {
            _isSpawningCollectibles = true;
            StartCoroutine(SpawnCollectiblesRoutine());
        }
    }

    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        if (_spawnedCharacters.TryGetValue(player, out NetworkObject obj))
        {
            runner.Despawn(obj);
            _spawnedCharacters.Remove(player);
        }
    }

    // ---------------- Collectibles ----------------

    private IEnumerator SpawnCollectiblesRoutine()
    {
        while (_runner != null &&
               _runner.IsRunning &&
               _collectiblesSpawned < totalCollectiblesToSpawn)
        {
            SpawnCollectible();
            _collectiblesSpawned++;

            yield return new WaitForSeconds(collectibleSpawnInterval);
        }
    }

    private void SpawnCollectible()
    {
        if (_runner == null || !_runner.IsServer)
            return;

        if (collectiblePrefab.Equals(default(NetworkPrefabRef)))
            return;

        if (collectibleSpawnPositions == null || collectibleSpawnPositions.Count == 0)
            return;

        // Elegir posición aleatoria
        int index = UnityEngine.Random.Range(0, collectibleSpawnPositions.Count);
        Vector3 spawnPos = collectibleSpawnPositions[index].position;

        _runner.Spawn(collectiblePrefab, spawnPos, Quaternion.identity, null);
    }

    // ---------------- Input movimiento ----------------

    public void OnInput(NetworkRunner runner, NetworkInput input)
{
    NetworkInputData data = new NetworkInputData();

    float h = Input.GetAxisRaw("Horizontal"); // A / D
    float v = Input.GetAxisRaw("Vertical");   // W / S

    Vector3 move = new Vector3(h, 0f, v);

    // Si hay input, lo convertimos a espacio de cámara
    if (move.sqrMagnitude > 0.001f)
    {
        Transform cam = Camera.main != null ? Camera.main.transform : null;

        if (cam != null)
        {
            // Forward de la cámara, pero plano (sin inclinación vertical)
            Vector3 forward = cam.forward;
            forward.y = 0f;
            forward.Normalize();

            // Right de la cámara, también plano
            Vector3 right = cam.right;
            right.y = 0f;
            right.Normalize();

            // W/S = adelante/atrás, A/D = izquierda/derecha, todo relativo a la cámara
            move = forward * v + right * h;
        }
    }

    data.direction = move;
    input.Set(data);
}


    // ---- Callbacks vacíos obligatorios ----
    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) { }
    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) { }
    public void OnConnectedToServer(NetworkRunner runner) { }
    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) { }
    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) { }
    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) { }
    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) { }
    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) { }
    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) { }
    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) { }
    public void OnSceneLoadDone(NetworkRunner runner) { }
    public void OnSceneLoadStart(NetworkRunner runner) { }
    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) { }
    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data) { }
    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) { }
}

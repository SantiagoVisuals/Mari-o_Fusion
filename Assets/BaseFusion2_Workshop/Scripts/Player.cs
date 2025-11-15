using Fusion;
using UnityEngine;

public class Player : NetworkBehaviour
{
    [Header("Visual")]
    [SerializeField] private Renderer bodyRenderer;   // opcional, pero déjalo asignado
    [SerializeField] private Color[] playerColors;

    private NetworkCharacterController _cc;

    [Networked] public int Score        { get; private set; }
    [Networked] public int PlayerNumber { get; private set; }
    [Networked] public int ColorIndex   { get; private set; }

    private void Awake()
    {
        _cc = GetComponent<NetworkCharacterController>();
    }

    public override void Spawned()
    {
        // El host decide un color aleatorio para cada jugador
        if (Object.HasStateAuthority)
        {
            if (playerColors != null && playerColors.Length > 0)
            {
                ColorIndex = Random.Range(0, playerColors.Length);
            }
        }

        // Aplicar el color con el valor actual de ColorIndex
        ApplyColor();

        // Asignar cámara en tercera persona solo al jugador local
        if (Object.HasInputAuthority && Camera.main != null)
        {
            ThirdPersonCamera cam = Camera.main.GetComponent<ThirdPersonCamera>();
            if (cam != null)
                cam.SetTarget(transform);
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
            return;

        if (GetInput(out NetworkInputData data))
        {
            Vector3 dir = data.direction;

            if (dir.sqrMagnitude > 1f)
                dir.Normalize();

            _cc.Move(dir * 5f * Runner.DeltaTime);

            if (dir.sqrMagnitude > 0.0001f)
                transform.forward = dir;
        }
    }

    // Muy importante: se llama después de la simulación para pintar con el ColorIndex más reciente
    public override void Render()
    {
        ApplyColor();
    }

    // ---------- COLOR ----------

    private void ApplyColor()
    {
        if (playerColors == null || playerColors.Length == 0)
            return;

        int idx = Mathf.Clamp(ColorIndex, 0, playerColors.Length - 1);
        Color c = playerColors[idx];

        // 1) Cambiar el bodyRenderer si está asignado
        if (bodyRenderer != null)
        {
            bodyRenderer.material.color = c;
        }

        // 2) Por si el mesh visible es otro, pintamos TODOS los Renderers hijos
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (var r in renderers)
        {
            r.material.color = c;
        }
    }

    // ---------- OTROS DATOS DE JUGADOR ----------

    public void InitPlayerNumber(int number)
    {
        if (!Object.HasStateAuthority)
            return;

        PlayerNumber = number;
    }

    public void AddScore(int amount)
    {
        if (!Object.HasStateAuthority)
            return;

        Score += amount;
    }
}

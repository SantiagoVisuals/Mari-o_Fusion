using Fusion;
using UnityEngine;

public class Collectible : NetworkBehaviour
{
    // Posición sincronizada para que host y client vean el objeto en el mismo sitio
    [Networked] private Vector3 NetPosition { get; set; }

    // Candado: evita sumar más de una vez por collectible
    [Networked] private bool Collected { get; set; }

    public override void Spawned()
    {
        // El host guarda la posición inicial
        if (Object.HasStateAuthority)
        {
            NetPosition = transform.position;
        }

        // Todos aplican la posición de red
        transform.position = NetPosition;
    }

    public override void FixedUpdateNetwork()
    {
        // Mantener la posición sincronizada
        transform.position = NetPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Solo el host y solo si ESTE collectible no se ha cobrado aún
        if (!Object.HasStateAuthority || Collected)
            return;

        Player player = other.GetComponentInParent<Player>();
        if (player == null)
            return;

        Collected = true;          // 🔒 ya no vuelve a sumar
        player.AddScore(1);        // +1 punto exacto
        Runner.Despawn(Object);    // Se destruye en toda la red
    }
}

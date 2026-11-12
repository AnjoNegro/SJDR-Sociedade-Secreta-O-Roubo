
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class EnvironmentDoorTrigger : MonoBehaviour
{
    public enum Destination
    {
        Plaza,
        BarbaraHouse,
        BaraoHouse
    }

    [Header("Destino desta porta")]
    public Destination destination;

    [Header("Gerenciador")]
    public EnvironmentManager environmentManager;

    private void Reset()
    {
        Collider triggerCollider = GetComponent<Collider>();
        triggerCollider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player =
            other.GetComponent<PlayerController>();

        if (player == null)
            player = other.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        if (environmentManager == null)
        {
            environmentManager =
                FindFirstObjectByType<EnvironmentManager>();
        }

        if (environmentManager == null)
        {
            Debug.LogError(
                "SJDR: Gerenciador de ambientes não encontrado."
            );
            return;
        }

        switch (destination)
        {
            case Destination.Plaza:
                environmentManager.ReturnToPlaza();
                break;

            case Destination.BarbaraHouse:
                environmentManager.EnterBarbaraHouse();
                break;

            case Destination.BaraoHouse:
                environmentManager.EnterBaraoHouse();
                break;
        }
    }
}


using UnityEngine;

public class EnvironmentManager : MonoBehaviour
{
    [Header("Ambientes")]
    [SerializeField] private GameObject plaza;
    [SerializeField] private GameObject barbaraHouse;
    [SerializeField] private GameObject baraoHouse;

    public enum Environment
    {
        Plaza,
        BarbaraHouse,
        BaraoHouse
    }

    public Environment CurrentEnvironment { get; private set; }

    public void Configure(
        GameObject plazaObject,
        GameObject barbaraObject,
        GameObject baraoObject)
    {
        plaza = plazaObject;
        barbaraHouse = barbaraObject;
        baraoHouse = baraoObject;

        ReturnToPlaza();
    }

    public void ReturnToPlaza()
    {
        SetEnvironment(Environment.Plaza);
    }

    public void EnterBarbaraHouse()
    {
        SetEnvironment(Environment.BarbaraHouse);
    }

    public void EnterBaraoHouse()
    {
        SetEnvironment(Environment.BaraoHouse);
    }

    private void SetEnvironment(Environment target)
    {
        if (plaza == null ||
            barbaraHouse == null ||
            baraoHouse == null)
        {
            Debug.LogError(
                "SJDR: Um ou mais ambientes não foram configurados."
            );
            return;
        }

        // Desativa todos antes de ativar o destino.
        plaza.SetActive(false);
        barbaraHouse.SetActive(false);
        baraoHouse.SetActive(false);

        switch (target)
        {
            case Environment.Plaza:
                plaza.SetActive(true);
                break;

            case Environment.BarbaraHouse:
                barbaraHouse.SetActive(true);
                break;

            case Environment.BaraoHouse:
                baraoHouse.SetActive(true);
                break;
        }

        CurrentEnvironment = target;

        Debug.Log("SJDR: Ambiente ativado: " + target);
    }
}

using UnityEngine;

public class PanelManager : MonoBehaviour
{
    [Header("Paneles de navegación")]
    public GameObject panelHome;
    public GameObject panelComoJugar;

    [Header("UI del juego")]
    public GameObject scoreUI;
    public GameObject timerUI;

    void Start()
    {
        // Al iniciar la app, mostrar solo el Home y ocultar todo lo demás
        panelHome.SetActive(true);
        panelComoJugar.SetActive(false);
        scoreUI.SetActive(false);
        timerUI.SetActive(false);
    }

    public void EmpezarJuego()
    {
        panelHome.SetActive(false);
        panelComoJugar.SetActive(false);

        scoreUI.SetActive(true);
        timerUI.SetActive(true);

        MoleManager.Instance.IniciarJuego();
    }

    public void MostrarComoJugar()
    {
        panelHome.SetActive(false);
        panelComoJugar.SetActive(true);
    }

    public void MostrarHome()
    {
        panelHome.SetActive(true);
        panelComoJugar.SetActive(false);
        scoreUI.SetActive(false);
        timerUI.SetActive(false);
    }
}
